using System;
using Azure.Storage.Blobs;

namespace hrs.api.Shared.Cdn;

public class CdnUrlTransformer(IConfiguration configuration, BlobServiceClient blobServiceClient)
{
    //we receive a storage url
    public string transformToCdnUrl(string storageUrl)
    {
        ArgumentNullException.ThrowIfNull(storageUrl);

        //read the front door host to be configured in app service web app
        var frontDoorHost = configuration["AZURE_FRONTDOOR_HOSTNAME"];

        // if we do NotFiniteNumberException have it may be because we are doing local dev we return the storage url
        if (string.IsNullOrEmpty(frontDoorHost))
        {
            return storageUrl;
        }

        // otherwise we will turn the string into a uri object
        if (Uri.TryCreate(storageUrl, UriKind.Absolute, out var uri))
        {
            var storageHost = blobServiceClient.Uri.Host;

            //if host does not match storage host we will retun storage url
            if (!string.Equals(uri.Host, storageHost, StringComparison.OrdinalIgnoreCase))
            {
                return storageUrl;
            }
            //create brand new storage url
            var uriBuilder = new UriBuilder(uri)
            {
                Host = frontDoorHost
            };
            return uriBuilder.Uri.ToString();

        }
        return storageUrl;


    }
}
