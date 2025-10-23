using System.Text.Json;
using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Models.Entities;
using FloraGuide.API.Repositories.Interfaces;
using FloraGuide.API.Services.Interfaces;

namespace FloraGuide.API.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly string _firebaseApiKey;

    public AuthService(
        IUserRepository userRepository,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _httpClient = httpClient;
        _firebaseApiKey = configuration["Firebase:WebApiKey"] 
            ?? throw new InvalidOperationException("Firebase API Key not configured");
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.UsernameExistsAsync(request.Username))
        {
            return new AuthResponse(string.Empty, "Username already exists");
        }

        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            return new AuthResponse(string.Empty, "Email already exists");
        }

        try
        {
            var firebaseRequest = new
            {
                email = request.Email,
                password = request.Password,
                returnSecureToken = true
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={_firebaseApiKey}",
                firebaseRequest
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new AuthResponse(string.Empty, $"Firebase registration failed: {error}");
            }

            var firebaseResponse = await response.Content.ReadFromJsonAsync<FirebaseAuthResponse>();

            if (firebaseResponse == null)
            {
                return new AuthResponse(string.Empty, "Invalid response from Firebase");
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FirebaseUid = firebaseResponse.LocalId,
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);

            return new AuthResponse(
                string.Empty,
                "Registration successful. Please verify your email.",
                firebaseResponse.LocalId
            );
        }
        catch (Exception ex)
        {
            return new AuthResponse(string.Empty, $"Registration failed: {ex.Message}");
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null)
        {
            return new AuthResponse(string.Empty, "Invalid username or password");
        }

        try
        {
            var firebaseRequest = new
            {
                email = user.Email,
                password = request.Password,
                returnSecureToken = true
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_firebaseApiKey}",
                firebaseRequest
            );

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResponse(string.Empty, "Invalid username or password");
            }

            var firebaseResponse = await response.Content.ReadFromJsonAsync<FirebaseAuthResponse>();

            if (firebaseResponse == null)
            {
                return new AuthResponse(string.Empty, "Invalid response from Firebase");
            }

            return new AuthResponse(firebaseResponse.IdToken, "Login successful", firebaseResponse.LocalId);
        }
        catch (Exception ex)
        {
            return new AuthResponse(string.Empty, $"Login failed: {ex.Message}");
        }
    }
}