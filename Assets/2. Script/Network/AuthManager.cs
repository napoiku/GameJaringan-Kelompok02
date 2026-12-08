using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro; // Gunakan TMP_InputField & TMP_Text jika memakai TextMeshPro

public class AuthManager : MonoBehaviour
{
    [Header("API Config")]
    [SerializeField] private string baseURL = "http://localhost:5000/api";

    [Header("UI References (Sesuaikan dengan UI kamu)")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;

    [Header("Panel Navigation")]
    [SerializeField] private GameObject authPanel;
    [SerializeField] private GameObject mainMenuPanel;

    private void Start()
    {
        if (loginButton != null)
            loginButton.onClick.AddListener(OnLoginClicked);

        if (registerButton != null)
            registerButton.onClick.AddListener(OnRegisterClicked);
    }

    public void OnLoginClicked()
    {
        if (string.IsNullOrEmpty(usernameInput.text) || string.IsNullOrEmpty(passwordInput.text))
        {
            ShowFeedback("Username dan password tidak boleh kosong!", Color.red);
            return;
        }
        StartCoroutine(SendAuthRequest("/login", usernameInput.text, passwordInput.text, isLogin: true));
    }

    public void OnRegisterClicked()
    {
        if (string.IsNullOrEmpty(usernameInput.text) || string.IsNullOrEmpty(passwordInput.text))
        {
            ShowFeedback("Username dan password tidak boleh kosong!", Color.red);
            return;
        }
        StartCoroutine(SendAuthRequest("/register", usernameInput.text, passwordInput.text, isLogin: false));
    }

    private IEnumerator SendAuthRequest(string endpoint, string username, string password, bool isLogin)
    {
        SetButtonsInteractable(false);
        ShowFeedback("Memproses...", Color.yellow);

        // 1. Siapkan Payload JSON
        AuthRequestPayload payload = new AuthRequestPayload
        {
            username = username,
            password = password
        };
        string jsonPayload = JsonUtility.ToJson(payload);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);

        // 2. Buat POST Request dengan Raw JSON Body
        using (UnityWebRequest request = new UnityWebRequest(baseURL + endpoint, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            SetButtonsInteractable(true);

            // 3. Parse Response dari Server (baik 200/201 maupun 400/401/409)
            string responseText = request.downloadHandler.text;
            AuthResponse response = null;

            if (!string.IsNullOrEmpty(responseText))
            {
                response = JsonUtility.FromJson<AuthResponse>(responseText);
            }

            if (request.result == UnityWebRequest.Result.Success)
            {
                ShowFeedback(response.message, Color.green);

                // Simpan sesi user agar bisa dipakai oleh ScoreManager / Leaderboard
                PlayerPrefs.SetInt("UserId", response.userId);
                PlayerPrefs.SetString("Username", response.username);
                PlayerPrefs.Save();

                Debug.Log($"[AuthManager] Berhasil! UserID: {response.userId}, Username: {response.username}");

                if (isLogin)
                {
                    // Pindah ke Main Menu setelah jeda singkat
                    yield return new WaitForSeconds(0.8f);
                    if (authPanel != null) authPanel.SetActive(false);
                    if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
                }
            }
            else
            {
                // Menampilkan pesan error spesifik dari backend (misal: "Username sudah digunakan!")
                string errorMsg = (response != null && !string.IsNullOrEmpty(response.message))
                    ? response.message
                    : $"Error koneksi: {request.error}";

                ShowFeedback(errorMsg, Color.red);
                Debug.LogWarning($"[AuthManager] Gagal: {errorMsg}");
            }
        }
    }

    private void ShowFeedback(string message, Color color)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color;
        }
    }

    private void SetButtonsInteractable(bool state)
    {
        if (loginButton != null) loginButton.interactable = state;
        if (registerButton != null) registerButton.interactable = state;
    }
}

// --- DATA MODELS UNTUK JSON ---
[System.Serializable]
public class AuthRequestPayload
{
    public string username;
    public string password;
}

[System.Serializable]
public class AuthResponse
{
    public string status;
    public string message;
    public int userId;
    public string username;
}