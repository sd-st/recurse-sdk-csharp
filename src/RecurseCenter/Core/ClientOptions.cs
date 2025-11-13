using System;
using System.Net.Http;

namespace RecurseCenter.Core;

public struct ClientOptions()
{
    public static readonly int DefaultMaxRetries = 2;

    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(1);

    public HttpClient HttpClient { get; set; } = new();

    Lazy<Uri> _baseUrl = new(() =>
        new Uri(
            Environment.GetEnvironmentVariable("RECURSE_CENTER_BASE_URL")
                ?? "https://www.recurse.com/api/v1"
        )
    );
    public Uri BaseUrl
    {
        readonly get { return _baseUrl.Value; }
        set { _baseUrl = new(() => value); }
    }

    public bool ResponseValidation { get; set; } = false;

    public int? MaxRetries { get; set; }

    public TimeSpan? Timeout { get; set; }

    /// <summary>
    /// OAuth 2.0 access token or personal access token
    /// </summary>
    Lazy<string?> _apiKey = new(() => Environment.GetEnvironmentVariable("RECURSE_CENTER_API_KEY"));

    /// <summary>
    /// OAuth 2.0 access token or personal access token
    /// </summary>
    public string? APIKey
    {
        readonly get { return _apiKey.Value; }
        set { _apiKey = new(() => value); }
    }

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    Lazy<string?> _username = new(() =>
        Environment.GetEnvironmentVariable("RECURSE_CENTER_USERNAME")
    );

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    public string? Username
    {
        readonly get { return _username.Value; }
        set { _username = new(() => value); }
    }

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    Lazy<string?> _password = new(() =>
        Environment.GetEnvironmentVariable("RECURSE_CENTER_PASSWORD")
    );

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    public string? Password
    {
        readonly get { return _password.Value; }
        set { _password = new(() => value); }
    }
}
