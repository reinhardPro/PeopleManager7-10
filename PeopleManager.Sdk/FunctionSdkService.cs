using System.Net.Http.Json;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Sdk
{
    public class FunctionSdkService(IHttpClientFactory httpClientFactory)
    {
        //Find
        public async Task<IList<FunctionResult>> Find()
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/functions";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<IList<FunctionResult>>();

            return result ?? new List<FunctionResult>();
        }

        //Get
        public async Task<FunctionResult?> Get(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/functions/{id}";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<FunctionResult>();

            return result;
        }

        //Create
        public async Task<ServiceResult<FunctionResult>> Create(FunctionRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/functions";

            var response = await httpClient.PostAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<FunctionResult>>();

            return result ?? new ServiceResult<FunctionResult>().NoContent();
        }

        //Update
        public async Task<ServiceResult<FunctionResult>> Update(int id, FunctionRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/functions/{id}";

            var response = await httpClient.PutAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<FunctionResult>>();

            return result ?? new ServiceResult<FunctionResult>().NoContent();
        }

        //Delete
        public async Task<ServiceResult> Delete(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/functions/{id}";

            var response = await httpClient.DeleteAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult>();
            return result ?? new ServiceResult().NoContent();
        }
    }
}
