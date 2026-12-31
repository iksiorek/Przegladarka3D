namespace Przegladarka3D.Core.Gui;
using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using System.IO;
using System.Text;

public class ConverterReader
{
	public ConverterReader()
	{
	}

	public (Vector3[],int[],Vector3[]) Load(String path)
	{
		if(!File.Exists(path)) return (null,null,null);
		String extension = Path.GetExtension(path).ToLowerInvariant();
		if(extension == ".obj") return ObjReader(path);
		return IsAsciiStl(path) ? AsciiStlReader(path) : StlReader(path);
	}

	bool IsAsciiStl(String path)
	{
		using FileStream stream = File.OpenRead(path);
		using BinaryReader br = new (stream);
		byte[] header = br.ReadBytes(80);
		if(header.Length < 80) return true;
		String text = Encoding.ASCII.GetString(header);
		if(!text.TrimStart().StartsWith("solid",StringComparison.OrdinalIgnoreCase)) return false;
		if(stream.Length < 84) return true;
		uint triangles = br.ReadUInt32();
		return stream.Length != 84 + (long)triangles * 50;
	}

	public (Vector3[],int[],Vector3[]) StlReader(string file)
	{
		if(!File.Exists(file)) return (null,null,null);
		using BinaryReader br = new BinaryReader(File.Open(file,FileMode.Open),Encoding.ASCII);
		br.ReadBytes(80);
		uint triangleCount = br.ReadUInt32();
		Vector3[] points = new Vector3[triangleCount*3];
		int[] indices = new int[triangleCount*3];
		Vector3[] normals = new Vector3[triangleCount*3];
		for(int i = 0; i < triangleCount; i++)
		{
			Vector3 normal = new Vector3(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
			for(int j = 0; j < 3; j++)
			{
				points[i*3+j] = new Vector3(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
				indices[i*3+j] = i*3+j;
				normals[i*3+j] = normal;
			}
			br.ReadBytes(2);
		}
		return (points,indices,normals);
	}

	public (Vector3[],int[],Vector3[]) AsciiStlReader(string file)
	{
		if(!File.Exists(file)) return (null,null,null);
		String[] tokens = File.ReadAllText(file).Split((char[])null,StringSplitOptions.RemoveEmptyEntries);
		List<Vector3> points = new ();
		List<int> indices = new ();
		List<Vector3> normals = new ();
		int i = 0;
		while(i < tokens.Length)
		{
			if(tokens[i] != "facet" || i+5 >= tokens.Length || tokens[i+1] != "normal")
			{
				i++;
				continue;
			}
			Vector3 normal = new (ParseFloat(tokens[i+2]),ParseFloat(tokens[i+3]),ParseFloat(tokens[i+4]));
			i += 5;
			if(i+1 < tokens.Length && tokens[i] == "outer" && tokens[i+1] == "loop") i += 2;
			Vector3[] vertices = new Vector3[3];
			int collected = 0;
			while(i+4 <= tokens.Length && tokens[i] == "vertex" && collected < 3)
			{
				vertices[collected] = new Vector3(ParseFloat(tokens[i+1]),ParseFloat(tokens[i+2]),ParseFloat(tokens[i+3]));
				collected++;
				i += 4;
			}
			if(i+1 < tokens.Length && tokens[i] == "endloop") i += 2;
			if(i < tokens.Length && tokens[i] == "endfacet") i++;
			if(collected == 3) AddTriangle(points,indices,normals,vertices[0],vertices[1],vertices[2],normal);
		}
		if(points.Count == 0) return (null,null,null);
		return (points.ToArray(),indices.ToArray(),normals.ToArray());
	}

	public (Vector3[],int[],Vector3[]) ObjReader(string file)
	{
		if(!File.Exists(file)) return (null,null,null);
		List<Vector3> positions = new ();
		List<Vector3> fileNormals = new ();
		List<Vector3> points = new ();
		List<int> indices = new ();
		List<Vector3> normals = new ();
		foreach(String line in File.ReadLines(file))
		{
			String trimmed = line.Trim();
			if(trimmed.Length == 0 || trimmed.StartsWith("#")) continue;
			String[] parts = trimmed.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
			if(parts.Length == 0) continue;
			if(parts[0] == "v" && parts.Length >= 4)
			{
				positions.Add(new Vector3(ParseFloat(parts[1]),ParseFloat(parts[2]),ParseFloat(parts[3])));
			}
			else if(parts[0] == "vn" && parts.Length >= 4)
			{
				fileNormals.Add(new Vector3(ParseFloat(parts[1]),ParseFloat(parts[2]),ParseFloat(parts[3])));
			}
			else if(parts[0] == "f" && parts.Length >= 4)
			{
				List<int> vertices = new ();
				List<Vector3> vertexNormals = new ();
				bool ok = true;
				for(int i = 1; i < parts.Length; i++)
				{
					String[] element = parts[i].Split('/');
					int vertexIndex = int.Parse(element[0],CultureInfo.InvariantCulture);
					if(vertexIndex < 0) vertexIndex = positions.Count + vertexIndex + 1;
					vertexIndex -= 1;
					if(vertexIndex < 0 || vertexIndex >= positions.Count)
					{
						ok = false;
						break;
					}
					Vector3 normal = Vector3.Up;
					if(element.Length >= 3 && element[2].Length > 0)
					{
						int normalIndex = int.Parse(element[2],CultureInfo.InvariantCulture);
						if(normalIndex < 0) normalIndex = fileNormals.Count + normalIndex + 1;
						normalIndex -= 1;
						if(normalIndex >= 0 && normalIndex < fileNormals.Count) normal = fileNormals[normalIndex];
					}
					vertices.Add(vertexIndex);
					vertexNormals.Add(normal);
				}
				if(!ok) continue;
				for(int i = 1; i < vertices.Count - 1; i++)
				{
					AddTriangle(points,indices,normals,
						positions[vertices[0]],positions[vertices[i]],positions[vertices[i+1]],
						vertexNormals[0],vertexNormals[i],vertexNormals[i+1]);
				}
			}
		}
		if(points.Count == 0) return (null,null,null);
		if(fileNormals.Count == 0)
		{
			for(int i = 0; i < indices.Count; i += 3)
			{
				Vector3 a = points[indices[i]];
				Vector3 b = points[indices[i+1]];
				Vector3 c = points[indices[i+2]];
				Vector3 n = Vector3.Cross(b-a,c-a);
				if(n.LengthSquared() > 0.000001f) n.Normalize();
				normals[indices[i]] = n;
				normals[indices[i+1]] = n;
				normals[indices[i+2]] = n;
			}
		}
		return (points.ToArray(),indices.ToArray(),normals.ToArray());
	}

	static float ParseFloat(String text)
	{
		return float.Parse(text,CultureInfo.InvariantCulture);
	}

	void AddTriangle(List<Vector3> points, List<int> indices, List<Vector3> normals, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
	{
		AddTriangle(points,indices,normals,a,b,c,n,n,n);
	}

	void AddTriangle(List<Vector3> points, List<int> indices, List<Vector3> normals, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
	{
		int offset = points.Count;
		points.Add(a);
		points.Add(b);
		points.Add(c);
		indices.Add(offset);
		indices.Add(offset+1);
		indices.Add(offset+2);
		normals.Add(na);
		normals.Add(nb);
		normals.Add(nc);
	}
}
