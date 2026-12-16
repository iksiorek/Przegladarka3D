namespace Przegladarka3D.Core.Gui;
using System;
using Microsoft.Xna.Framework;
using System.IO;
using System.Text;

public class ConverterReader{
	public ConverterReader(){
		
	}
	//TO DO: dopisać obsługę innych formatów kiedyś.	
	public (Vector3[],int[],Vector3[]) STLReader(string file){
	    Vector3[] pos;
	    UInt32 ntriangle;
	    int[] indicies;
	    if (!File.Exists(file)) return (null,null,null);
        using (BinaryReader br = new BinaryReader(File.Open(file,FileMode.Open), Encoding.ASCII))
        {
            br.ReadBytes(80);                    // Naglowek(syf)
            ntriangle = br.ReadUInt32();
            pos = new Vector3[ntriangle*3];
            indicies = new int[ntriangle*3];
            Vector3[] normals = new Vector3[ntriangle*3];
            for(int i = 0; i < ntriangle; i++)
			{
                float[] normal = {br.ReadSingle(), br.ReadSingle(),br.ReadSingle()};
				for(int j =0;j<3;j++)
				{
	                pos[i*3+j]= new Vector3(br.ReadSingle(),br.ReadSingle(),br.ReadSingle());
	                indicies[i*3+j] = i*3+j;
	                normals[i*3+j] = new Vector3(normal[0],normal[1],normal[2]);
				}
	            br.ReadBytes(2); // Atrybuty ?
            } 
            return (pos, indicies, normals);
        }
	}
} 
