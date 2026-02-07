using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using static KandyKaffeWeb_.Utility.SD;


namespace KandyKaffeWeb_.Service
{
    public class BaseService : IBaseService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenProvider _tokenProvider;
        public BaseService(IHttpClientFactory httpClientFactory, ITokenProvider tokenProvider)
        {
            _httpClientFactory = httpClientFactory;
            _tokenProvider = tokenProvider;
        }

        public async Task<ResponseDto?> SendAsync(RequestDto requestDto , bool withBearer = true)
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("KandyKaffeAPI");
                HttpRequestMessage message = new();
                if (requestDto.ContentType == ContentType.MultipartFormData)
                {
                    message.Headers.Add("Accept", "*/*");
                }
                else
                    message.Headers.Add("Accept", "application/json");
                //token

                if (withBearer) 
                { 
                    var token = _tokenProvider.GetToken();
                    if (!string.IsNullOrEmpty(token))
                    {
                        message.Headers.Add("Authorization",$"Bearer {token}");
                    }
                }

                message.RequestUri = new Uri(requestDto.Url);

                if(requestDto.ContentType == ContentType.MultipartFormData)
                {
                    var content = new MultipartFormDataContent();

                    foreach(var prop in requestDto.Data.GetType().GetProperties())
                    {
                        var propValue = prop.GetValue(requestDto.Data);

                        if(propValue is FormFile)
                        {
                            var file = (FormFile)propValue;

                            if(file != null)
                            {
                                content.Add(new StreamContent(file.OpenReadStream()), prop.Name, file.FileName);
                            }
                            
                        }
                        else
                        {
                            
                            content.Add(new StringContent(propValue == null ? "" : propValue.ToString()), prop.Name);
                            
                        }
                    }
                    message.Content = content;

                }
                else

                if (requestDto.Data != null)
                {
                    message.Content = new StringContent(JsonConvert.SerializeObject(requestDto.Data), Encoding.UTF8, "application/json");
                }
                HttpResponseMessage? apiResponse = null;

                switch (requestDto.ApiType)
                {
                    case ApiType.POST:
                        message.Method = HttpMethod.Post;
                        break;

                    case ApiType.PUT:
                        message.Method = HttpMethod.Put;
                        break;

                    case ApiType.DELETE:
                        message.Method = HttpMethod.Delete;
                        break;

                    default:
                        message.Method = HttpMethod.Get;
                        break;
                }
                
                apiResponse = await client.SendAsync(message);

                switch (apiResponse.StatusCode)
                {
                    case HttpStatusCode.NotFound:
                        return new() { IsSuccess = false, Message = "Not Found" };

                    case HttpStatusCode.Forbidden:
                        return new() { IsSuccess = false, Message = "Access Denied" };

                    case HttpStatusCode.Unauthorized:
                        return new() { IsSuccess = false, Message = "Unauthorized" };

                    case HttpStatusCode.InternalServerError:
                        return new() { IsSuccess = false, Message = "Internal Server Error" };

                    case HttpStatusCode.BadRequest:
                        var badRequestContent = await apiResponse.Content.ReadAsStringAsync();
                        return new() { IsSuccess = false, Message = "Bad Request" };

                    //case HttpStatusCode.BadRequest:
                    //    var badRequestContent = await apiResponse.Content.ReadAsStringAsync();
                    //    return new() { IsSuccess = false, Message = $"Bad Request: {badRequestContent}" };

                    default:
                        var apiContent = await apiResponse.Content.ReadAsStringAsync();
                        var apiResponseDto = JsonConvert.DeserializeObject<ResponseDto>(apiContent);
                        return apiResponseDto;
                }
            }
            catch (Exception ex)
            {
                var dto = new ResponseDto
                {
                    Message = ex.Message.ToString(),
                    IsSuccess = false,
                };
                return dto;


            }
        }
    }
}
