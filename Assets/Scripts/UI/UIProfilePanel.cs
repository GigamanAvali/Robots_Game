using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;
using UnityEngine.UI;
using System;

public class UIProfilePanel : MonoBehaviour
{
	[SerializeField] private TMP_InputField inputField;
	[SerializeField] private TMP_Text selectedText;
	[SerializeField] private Transform content;
	[SerializeField] private UIProfilePlayerItem profileItemPrefab;
	[SerializeField] private UIMessagePanel messagePanel;
	[SerializeField] private Button buttonSelectProfile;
	[SerializeField] private Button buttonDeleteProfile;
	private List<PlayerProfile> playersProfiles = new List<PlayerProfile>();
	private List<UIProfilePlayerItem> playersProfilesItems = new List<UIProfilePlayerItem>();
	private PlayerProfile curPlayer = null;
	private UIProfilePlayerItem curPlayerItem = null;
	private string dataPath = Application.dataPath + "/../Saves";
	//private string key = "PlayersProfiles.json";
	private string key = "ProfileData.json";
	private string keyBin = "ProfileData.bin";
	private bool isBinary = false;

	void Start()
	{
		if (isBinary)
		{
			CheckProfilesBinaryData();
			GetProfilesBinary();
		}
		else
		{
			CheckProfilesData();
			GetProfilesText();
		}
		ShowProfiles();

		//string originalName = "Gigman_Robots_Game";
		//string encryptedName = TextEncryptor.Encrypt(originalName);
		//Debug.Log("Зашифровано: " + encryptedName);
		//string decryptedName = TextEncryptor.Decrypt(encryptedName);
		//Debug.Log("Расшифровано: " + decryptedName);
	}

	void Update()
	{

	}

	private void GetProfiles()
	{
		string playersProfilesStr = PlayerPrefs.GetString("PlayersProfiles", "");
		//playersProfilesStr = "";
		DeserializeProfilesData(playersProfilesStr);
	}

	public void SetProfiles()
	{
		string playersProfilesStr = JsonConvert.SerializeObject(playersProfiles);
		Debug.Log(playersProfilesStr);
		PlayerPrefs.SetString("PlayersProfiles", playersProfilesStr);
	}

	private void GetProfilesText()
	{
		string[] directories = Directory.GetDirectories(dataPath);

		foreach (string dirPath in directories)
		{
			string folderName = Path.GetFileName(dirPath);
			//Debug.Log($"Папка: {folderName} | Полный путь: {dirPath}");
			string patchPlayer = Path.Combine(dataPath, folderName);
			string playerProfileStr;
			string filePath = Path.Combine(patchPlayer, key);
			using (StreamReader reader = new(filePath))
			{
				playerProfileStr = reader.ReadToEnd();
			}
			PlayerProfile playerProfile = DeserializeProfileData(playerProfileStr);
			playersProfiles.Add(playerProfile);
		}
	}

	public void SetProfilesText()
	{
		foreach (var item in playersProfiles)
		{
			string patchPlayer = dataPath + "/Profile_" + item.PlayerName;
			if (!Directory.Exists(patchPlayer))
			{
				Directory.CreateDirectory(patchPlayer);
			}
			string playersProfileStr = JsonConvert.SerializeObject(item);
			string filePath = Path.Combine(patchPlayer, key);
			// Текстовый файл
			using (StreamWriter writer = new(filePath))
			{
				writer.Write(playersProfileStr);
			}
		}
	}
	private void GetProfilesBinary()
	{
		// Путь к файлу
		string filePath = Path.Combine(dataPath, keyBin);
		//string playersProfilesStr;
		playersProfiles = new List<PlayerProfile>();
		using (FileStream stream = new FileStream(filePath, FileMode.Open))
		using (BinaryReader reader = new BinaryReader(stream))
		{
			int count = reader.ReadInt32();
			for (int i = 0; i < count; i++)
			{
				PlayerProfile item = new PlayerProfile();
				item.PlayerName = reader.ReadString();
				item.Lvl = reader.ReadInt32();
				item.Time = reader.ReadSingle();
				playersProfiles.Add(item);
			}
		}
		//DeserializeProfilesData(playersProfilesStr);
	}

	public void SetProfilesBinary()
	{
		//string playersProfilesStr = JsonConvert.SerializeObject(playersProfiles);
		// Путь к файлу
		string filePath = Path.Combine(dataPath, keyBin);

		//Бинарный файл.
		using (FileStream stream = new FileStream(filePath, FileMode.Create))
		using (BinaryWriter writer = new BinaryWriter(stream))
		{
			writer.Write(playersProfiles.Count);
			foreach (var item in playersProfiles)
			{
				writer.Write(item.PlayerName);
				writer.Write(item.Lvl);
				writer.Write(item.Time);
			}
			//writer.Write(playersProfilesStr);
		}
	}

	private void CheckProfilesData()
	{
		// Проверка папки с сохранениями
		if (!Directory.Exists(dataPath))
		{
			//Если нет то создаем
			Directory.CreateDirectory(dataPath);
		}
		// Путь к файлу
		//string filePath = Path.Combine(dataPath, key);
		//if (!File.Exists(filePath))
		//{
		//	Debug.LogWarning("Файл сохранения не найден. Создаем новый профиль.");
		//	// Cоздаем файл с данными по умолчанию
		//	File.WriteAllText(filePath, "");
		//	return;
		//}
	}

	private void CheckProfilesBinaryData()
	{
		// Проверка папки с сохранениями
		if (!Directory.Exists(dataPath))
		{
			//Если нет то создаем
			Directory.CreateDirectory(dataPath);
		}
		// Путь к файлу
		string filePath = Path.Combine(dataPath, keyBin);
		if (!File.Exists(filePath))
		{
			using (FileStream stream = new FileStream(filePath, FileMode.Create))
			using (BinaryWriter writer = new BinaryWriter(stream))
			{
				writer.Write(0);
			}
		}
	}

	private void DeserializeProfilesData(string data)
	{
		// Десериализация с указанием конкретного типа
		
		if (data != "")
		{
			Debug.Log(data);
			playersProfiles = JsonConvert.DeserializeObject<List<PlayerProfile>>(data);
		}
		else
		{
			playersProfiles = new List<PlayerProfile>();
		}
	}

	private PlayerProfile DeserializeProfileData(string data)
	{
		PlayerProfile profile;

		if (data != "")
		{
			profile = JsonConvert.DeserializeObject<PlayerProfile>(data);
		}
		else
		{
			profile = new PlayerProfile();
		}
		return profile;
	}

	public void CreateProfile()
	{
		string newName = inputField.text;
		if (string.IsNullOrWhiteSpace(newName))
		{
			messagePanel.Show("Неверное имя", "Имя игрока не может быть пустым или состоять только из пробелов!");
			return;
		}
		if (HaveProfileName(newName))
		{
			messagePanel.Show("Неверное имя", $"Игрок с именем {newName} уже существует!");
			return;
		}
		curPlayer = new PlayerProfile();
		curPlayer.PlayerName = newName;
		playersProfiles.Add(curPlayer);
		if (isBinary)
			SetProfilesBinary();
		else
			SetProfilesText();
		CreatePlayerProfileItem(curPlayer);
		selectedText.text = $"Текущий игрок: {curPlayer.PlayerName}";
		string patchPlayer = dataPath + "/Profile_" + curPlayer.PlayerName;
		ScreenshotTaker.TakeScreenshot(patchPlayer, "Screenshot_1.png");
		//ShowProfiles();
	}

	private bool HaveProfileName(string name)
	{
		foreach (var item in playersProfiles)
		{
			if (item.PlayerName == name)
			{
				return true;
			}
		}
		return false;
	}

	public void SureForDeleteProfile()
	{
		messagePanel.Show("Удаление профиля",
		$"Вы уверены что хотите удалить профиль игрока {curPlayerItem.Profile.PlayerName} ?",
		CheckSuccess);
		//(success) =>
		//{
		//	if (success)
		//		DeleteProfile();
		//});
	}

	private void CheckSuccess(bool success)
	{
		//Debug.Log("CheckSuccess " + success);
		if (success)
			DeleteProfile();
	}

	private void DeleteProfile()
	{
		PlayerProfile itemForDelete = null;
		foreach (var item in playersProfiles)
		{
			if (curPlayerItem.Profile.PlayerName == item.PlayerName)
			{
				itemForDelete = item;
				break;
			}
		}
		curPlayerItem.gameObject.SetActive(false);
		playersProfiles.Remove(itemForDelete);
		DeleteSavesFolder();
		buttonSelectProfile.interactable = false;
		buttonDeleteProfile.interactable = false;

	}

	private void ShowProfiles()
	{
		string lastCurPlayerName = PlayerPrefs.GetString("LastPlayer", "");
		foreach (var item in playersProfiles)
		{
			CreatePlayerProfileItem(item);
			if (lastCurPlayerName == "")
			{
				curPlayer = item;
			}
			else if (item.PlayerName == lastCurPlayerName)
			{
				curPlayer = item;
			}
		}
		if (curPlayer != null)
			selectedText.text = $"Текущий игрок: {curPlayer.PlayerName}";
	}

	public void SetPlayerProfileItem(UIProfilePlayerItem item)
	{
		curPlayerItem = item;
		buttonSelectProfile.interactable = true;
		buttonDeleteProfile.interactable = true;
	}

	public void SelectProfile()
	{
		curPlayer = curPlayerItem.Profile;
		PlayerPrefs.SetString("LastPlayer", curPlayer.PlayerName);
		selectedText.text = $"Текущий игрок: {curPlayer.PlayerName}";
	}

	private void CreatePlayerProfileItem(PlayerProfile item)
	{
		var newItemPrefab = Instantiate(profileItemPrefab, content);
		newItemPrefab.SetData(item);
		newItemPrefab.gameObject.SetActive(true);
		playersProfilesItems.Add(newItemPrefab);
	}
	private void DeleteSavesFolder()
	{
		string patchPlayer = dataPath + "/Profile_" + curPlayerItem.Profile.PlayerName;
		if (!Directory.Exists(patchPlayer))
		{
			Debug.LogWarning("Папка не найдена: " + patchPlayer);
			return;
		}

		try
		{
			// 2. Второй параметр (true) удаляет папку вместе со всеми файлами и подпапками
			Directory.Delete(patchPlayer, true);
			Debug.Log("Папка и все её файлы успешно удалены.");
		}
		catch (IOException e)
		{
			// Возникнет, если какой-то файл из папки сейчас открыт в другом потоке или программе
			Debug.LogError("Не удалось удалить папку, один из файлов занят: " + e.Message);
		}
		catch (UnauthorizedAccessException e)
		{
			// Возникнет, если нет прав доступа или на файле стоит атрибут "Только для чтения" (ReadOnly)
			Debug.LogError("Нет прав на удаление папки: " + e.Message);
		}
	}
}
