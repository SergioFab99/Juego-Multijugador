using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class NameUI : MonoBehaviour
{
	[SerializeField] private TMP_InputField nameInputField;
	[SerializeField] private Button startButton;
	[SerializeField] private CinemachineCamera virtualCamera;

	private void Awake()
	{
		if (nameInputField == null)
			nameInputField = GetComponentInChildren<TMP_InputField>(true);
		if (startButton == null)
			startButton = GetComponentInChildren<Button>(true);
	}

	private void OnEnable()
	{
		if (startButton != null)
			startButton.onClick.AddListener(SetName);
		if (nameInputField != null)
			nameInputField.onValueChanged.AddListener(OnNameChanged);

		UpdateStartButtonState();
	}

	private void OnDisable()
	{
		if (startButton != null)
			startButton.onClick.RemoveListener(SetName);
		if (nameInputField != null)
			nameInputField.onValueChanged.RemoveListener(OnNameChanged);
	}

	private void OnNameChanged(string _)
	{
		UpdateStartButtonState();
	}

	private void UpdateStartButtonState()
	{
		if (startButton == null || nameInputField == null)
			return;

		var text = nameInputField.text?.Trim();
		startButton.interactable = !string.IsNullOrEmpty(text);
	}

	private void SetName()
	{
		var playerName = nameInputField != null ? nameInputField.text?.Trim() : string.Empty;
		if (string.IsNullOrEmpty(playerName))
			return;

		GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
		foreach (GameObject player in players)
		{
			if (player == null) continue;
			
			if(player.GetComponent<Player>().IsOwner)
			{
				virtualCamera.Follow = player.transform;
				virtualCamera.LookAt = player.transform;
			}
			player.SendMessage("SetName", playerName, SendMessageOptions.DontRequireReceiver);
		}

		Destroy(gameObject);
	}
}