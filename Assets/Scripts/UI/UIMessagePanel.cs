using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class UIMessagePanel : MonoBehaviour
{
	[SerializeField] private TMP_Text titleText;
	[SerializeField] private TMP_Text descrText;
	[SerializeField] private Button buttonOk;
	[SerializeField] private Button buttonCancel;
	private Action<bool> OnClose;

	void Start()
	{
	}

	void Update()
	{

	}

	public void Show(string title, string descr, Action<bool> _onClose = null)
	{
		titleText.text = title;
		descrText.text = descr;
		gameObject.SetActive(true);
		OnClose = _onClose;
	}

	private void Hide()
	{
		gameObject.SetActive(false);
	}

	public void ButtonOkPressed()
	{
		Hide();
		OnClose?.Invoke(true);
		OnClose = null;
	}

	public void ButtonCancelPressed()
	{
		Hide();
		OnClose?.Invoke(false);
		OnClose = null;
	}

}
