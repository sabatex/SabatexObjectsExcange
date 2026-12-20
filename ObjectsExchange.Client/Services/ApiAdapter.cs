using Microsoft.AspNetCore.Components;
using Sabatex.Core;
using Sabatex.Core.RadzenBlazor;
using Sabatex.RadzenBlazor;
using System;

namespace ObjectsExchange.Client.Services
{
    public class ApiAdapter:SabatexRadzenBlazorApiDataAdapter,IApiAdapter
    {
        public ApiAdapter(HttpClient httpClient, ILogger<SabatexRadzenBlazorApiDataAdapter> logger, NavigationManager navigationManager):base(httpClient, logger, navigationManager) { }

        public async Task<string> GetDataBaseBackupAsync()
        {
            return await httpClient.GetStringAsync(new Uri(baseUri, "v1/DataBaseBackup"));
        }

        public async Task<string> GetReadmeAsync()
        {

            return await httpClient.GetStringAsync(new Uri(baseUri, "readme"));


        }

        public async Task<QueryResult<TItem>> GetAsync<TItem, TKey>(QueryParams queryParams) where TItem : class, IEntityBase<TKey>
        {
            return await base.GetAsync<TItem, TKey>(queryParams);
        }




        }
    }
