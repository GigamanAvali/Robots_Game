using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProfile
{
	public string PlayerName;
	public int Lvl = 0;
	public float Time = 0;
	public MyVector MyVector = new MyVector( 1, 1, 2 );
	//public Vector3 vec = new Vector3(1, 1, 1);
}

public class MyVector
{
	public float X, Y, Z;
	public MyVector(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public MyVector()
	{
		X = 0;
		Y = 0;
		Z = 0;
	}
}
