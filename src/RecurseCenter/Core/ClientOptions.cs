using System;
using System.Net.Http;

namespace RecurseCenter.Core;

/// <summary>
/// A class representing the SDK client configuration.
/// </summary>
public struct ClientOptions()
{
    /// <summary>
    /// The default value used for <see cref="MaxRetries"/>.
    /// </summary>
    public static readonly int DefaultMaxRetries = 2;

    /// <summary>
    /// The default value used for <see cref="Timeout"/>.
    /// </summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The HTTP client to use for making requests in the SDK.
    /// </summary>
    public HttpClient HttpClient { get; set; } = new();

    Lazy<Uri> _baseUrl = new(() =>
        new Uri(
            Environment.GetEnvironmentVariable("RECURSE_CENTER_BASE_URL")
                ?? "https://www.recurse.com/api/v1"
        )
    );

    /// <summary>
    /// The base URL to use for every request.
    ///
    /// <para>Defaults to the production environment: https://www.recurse.com/api/v1</para>
    /// </summary>
    public Uri BaseUrl
    {
        readonly get { return _baseUrl.Value; }
        set { _baseUrl = new(() => value); }
    }

    /// <summary>
    /// Whether to validate every response before returning it.
    ///
    /// <para>Defaults to false, which means the shape of the response will not be
    /// validated upfront. Instead, validation will only occur for the parts of the
    /// response that are accessed.</para>
    /// </summary>
    public bool ResponseValidation { get; set; } = false;

    /// <summary>
    /// The maximum number of times to retry failed requests, with a short exponential backoff between requests.
    ///
    /// <para>
    /// Only the following error types are retried:
    /// <list type="bullet">
    ///   <item>Connection errors (for example, due to a network connectivity problem)</item>
    ///   <item>408 Request Timeout</item>
    ///   <item>409 Conflict</item>
    ///   <item>429 Rate Limit</item>
    ///   <item>5xx Internal</item>
    /// </list>
    /// </para>
    ///
    /// <para>The API may also explicitly instruct the SDK to retry or not retry a request.</para>
    ///
    /// <para>Defaults to 2 when null. Set to 0 to
    /// disable retries, which also ignores API instructions to retry.</para>
    /// </summary>
    public int? MaxRetries { get; set; }

    /// <summary>
    /// Sets the maximum time allowed for a complete HTTP call, not including retries.
    ///
    /// <para>This includes resolving DNS, connecting, writing the request body, server processing, as
    /// well as reading the response body.</para>
    ///
    /// <para>Defaults to <c>TimeSpan.FromMinutes(1)</c> when null.</para>
    /// </summary>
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
