// --------------------------------------------------------
// Author: Tim Harvey
// Created: 5/24/26
// 
// Summary: Simple class to handle opening a file from a
// fixed location.
// --------------------------------------------------------

using System;
using System.IO;

public class TxtFileOpener
{
	/// <summary>
	/// Open a txt file at the project file location.
	/// </summary>
	/// <returns></returns>
	public string OpenFile()
	{
		string filePath = @"TextFilterDocument.txt";
		string content = "";

        if (File.Exists(filePath))
		{
			content = File.ReadAllText(filePath);
		}
		else
		{
			Console.WriteLine($"The file path: \"{filePath}\" does not exist.");
		}

		return content;
    }
}
