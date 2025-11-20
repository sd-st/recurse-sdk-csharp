using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Models.Profiles;

namespace RecurseCenter.Services;

public sealed class ProfileService : IProfileService
{
    public IProfileService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ProfileService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public ProfileService(IRecurseCenterClient client)
    {
        _client = client;
    }

    public async Task<Profile> Retrieve(
        ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Identifier == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.Identifier' cannot be null");
        }

        HttpRequest<ProfileRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var profile = await response.Deserialize<Profile>(cancellationToken).ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            profile.Validate();
        }
        return profile;
    }

    public async Task<Profile> Retrieve(
        Identifier identifier,
        ProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return await this.Retrieve(parameters with { Identifier = identifier }, cancellationToken);
    }

    public async Task<List<Profile>> List(
        ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<ProfileListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var page = await response
            .Deserialize<List<Profile>>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            foreach (var item in page)
            {
                item.Validate();
            }
        }
        return page;
    }

    public async Task<Profile> RetrieveCurrent(
        ProfileRetrieveCurrentParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<ProfileRetrieveCurrentParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var profile = await response.Deserialize<Profile>(cancellationToken).ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            profile.Validate();
        }
        return profile;
    }
}
