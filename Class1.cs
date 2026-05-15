using System;
using System.Globalization;

public interface IName
{
	string GetName();
}
public class Person : IName
{
	public string GetName()
	{
		return "Person";
	}
}
public class Student : Person,IName
{
	public string GetName()
	{
		return "Student";
	}
}
