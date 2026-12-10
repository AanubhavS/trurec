using RestSharp;
using System.Text.Json;
using System.Threading.Tasks;
using TruHubReceiver;
using TruHubReceiver.Model;

public class ConnectivityApiClient
{
    private readonly RestClient _client;

    public ConnectivityApiClient(string baseUrl)
    {
        _client = new RestClient(baseUrl);
    }

    public async Task<ApiResponse> AdminLoginAsync(string email, string password, string role)
    {
        var request = new RestRequest("api/Account/VerifyLoginWeb", Method.Post);
        
        // ✅ Add parameters explicitly as form-data
        request.AddParameter("UserId", email, ParameterType.GetOrPost);
        request.AddParameter("Password", password, ParameterType.GetOrPost);
        request.AddParameter("UserRole", role, ParameterType.GetOrPost);
        request.AddParameter("FcmDeviceToken", "", ParameterType.GetOrPost);

        try
        {
            var response = await _client.ExecuteAsync(request);

            if (response.IsSuccessful)
            {
                if ((int)response.StatusCode == 200)
                {
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse>(response.Content);
                    return apiResponse;
                }
                else
                {

                    ApiResponse response1 = new ApiResponse();
                    response1.StatusCode = 201;
                    response1.Message = "Invalid login !";
                    return response1;
                }
            }
            else
            {
                Console.WriteLine($"Request failed with status code: {response.StatusCode}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            throw;
        }
    }
	public async Task<dynamic> GetChannelByUser(int UserId, string token)
    {
		var request = new RestRequest("api/ChannelDetails/GetChannelByUser", Method.Get);
		if (!string.IsNullOrEmpty(token))
		{
			request.AddHeader("Authorization", $"Bearer {token}");
		}


		
		request.AddParameter("UserId", UserId, ParameterType.GetOrPost);
		
		try
		{
			var response = await _client.ExecuteAsync(request);

			if (response.IsSuccessful)
			{
				if ((int)response.StatusCode == 200)
				{
					var apiResponse = JsonSerializer.Deserialize<ChannelApiResponse>(response.Content);
					return apiResponse;
				}
				else
				{

					ApiResponse response1 = new ApiResponse();
					response1.StatusCode = 201;
					response1.Message = "Invalid login !";
					return response1;
				}
			}
			else
			{
				Console.WriteLine($"Request failed with status code: {response.StatusCode}");
				return null;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Exception: {ex.Message}");
			throw;
		}
	}


}
