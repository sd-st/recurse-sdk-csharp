using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using Profiles = RecurseCenter.Models.Profiles;

namespace RecurseCenter.Services.Profiles;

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

    public async Task<Profiles::Profile> Retrieve(
        Profiles::ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<Profiles::ProfileRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var profile = await response
            .Deserialize<Profiles::Profile>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            profile.Validate();
        }
        return profile;
    }

    public async Task<List<Profiles::Profile>> List(
        Profiles::ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<Profiles::ProfileListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var page = await response
            .Deserialize<List<Profiles::Profile>>(cancellationToken)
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

    public async Task<Profiles::Profile> RetrieveCurrent(
        Profiles::ProfileRetrieveCurrentParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<Profiles::ProfileRetrieveCurrentParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var profile = await response
            .Deserialize<Profiles::Profile>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            profile.Validate();
        }
        return profile;
    }
}
