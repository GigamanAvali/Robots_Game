using System.IO;
using UnityEngine;

public static class ScreenshotTaker
{
	public static void TakeScreenshot(string fullPath)
	{
		ScreenCapture.CaptureScreenshot(fullPath);
		//Debug.Log($"Скриншот сохранён: {fullPath}");
	}

	public static void TakeScreenshot(string folderPath, string fileName)
	{
		//string fileName = $"Screenshot_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
		string fullPath = Path.Combine(folderPath, fileName);
		TakeScreenshot(fullPath);
	}
}