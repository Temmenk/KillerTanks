using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System.Threading.Tasks;

public class AuthenticationManager : MonoBehaviour
{
    public static AuthenticationManager Instance;

    public string PlayerID { get; private set; }
    public bool IsAuthenticated { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        await AuthenticatePlayer();
    }

    public async Task AuthenticatePlayer()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance
                    .SignInAnonymouslyAsync();
            }

            PlayerID = AuthenticationService.Instance.PlayerId;
            IsAuthenticated = true;

            Debug.Log("Authentication successful!");
            Debug.Log("Player ID: " + PlayerID);
        }
        catch (System.Exception e)
        {
            IsAuthenticated = false;
            Debug.LogError("Authentication failed: " + e.Message);
        }
    }
}