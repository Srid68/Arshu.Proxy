using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace CSharpApi
{
    public static class ApiEndpoints
    {
        static string internalProxyHost = "flyarshudata.arshucs.com";
        //string internalProxyHost = "uniarshuweb.arshucs.com";
        //string internalProxyHost = "ovharshuweb.velnk.com";
        //string internalProxyHost = "test.gluuie.com:7277";

        static readonly string internalWebProxyUrl = "https://" + internalProxyHost;
        static readonly string internalWSProxyUrl = "wss://" + internalProxyHost;

        private static async Task ProxyRequest(HttpContext httpContext, IHttpClientFactory httpClientFactory, Uri requestUri)
        {
            HttpClient client = httpClientFactory.CreateClient();

            try
            {
                #region Send Request

                var requestMessage = new HttpRequestMessage()
                {
                    RequestUri = requestUri,
                    Method = new HttpMethod(httpContext.Request.Method),
                    Content = new StreamContent(httpContext.Request.Body)
                };

                //requestMessage.Headers.UserAgent.ParseAdd(
                //    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/107.0.0.0 Safari/537.36"
                //);

                //Copy relevant headers from the original request
                foreach (var header in httpContext.Request.Headers)
                {
                    if (header.Key == "Set-Cookie")
                    {
                        // Every header should be added to the request message's headers collection,
                        // but Content-Length, Content-Type, etc. must be added to the Content's headers collection.
                        if (!requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray()) && requestMessage.Content != null)
                        {
                            requestMessage.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                        }
                    }
                }

                // Send the request and get the response
                // HttpCompletionOption.ResponseHeadersRead ensures we don't buffer the whole response
                // before sending it to the original client.
                var responseMessage = await client.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseHeadersRead,
                    httpContext.RequestAborted // Propagate cancellation
                );

                #endregion

                #region Copy Status/Headers

                // Copy the status code and headers from the internal API's response
                // to our proxy's response.
                httpContext.Response.StatusCode = (int)responseMessage.StatusCode;
                foreach (var header in responseMessage.Headers)
                {
                    httpContext.Response.Headers[header.Key] = header.Value.ToArray();
                }
                foreach (var header in responseMessage.Content.Headers)
                {
                    httpContext.Response.Headers[header.Key] = header.Value.ToArray();
                }

                // Remove the 'Transfer-Encoding' header as it's managed by the server.
                httpContext.Response.Headers.Remove("Transfer-Encoding");

                #endregion

                #region Stream Response

                // Stream the content from the internal API's response to our proxy's response
                await responseMessage.Content.CopyToAsync(httpContext.Response.Body);

                #endregion

            }
            catch (HttpRequestException ex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status502BadGateway;
                await httpContext.Response.WriteAsync("Error proxying request.[" + ex.Message + "]");
            }
        }

        public static void MapApiEndpoints(this WebApplication app)
        {
            //app.MapGet("/", () => Results.Json(new { message = "Hello World from C#!" }));

            // app.MapGet("/", async (HttpContext httpContext, HttpResponse httpResponse) =>
            // {
            //     string message = "Root Url";
            //     await httpContext.Response.WriteAsync(message).ConfigureAwait(false);
            // });

            #region Web Socket Proxy

            //app.Map("/ws/{*catch_all}", async (HttpContext context) =>
            //{
            //    if (context.WebSockets.IsWebSocketRequest)
            //    {
            //        using var clientWebSocket = new System.Net.WebSockets.ClientWebSocket();

            //        var targetUri = new Uri(internalWSProxyUrl + context.Request.Path + context.Request.QueryString);
            //        await clientWebSocket.ConnectAsync(targetUri, context.RequestAborted);

            //        using var serverWebSocket = await context.WebSockets.AcceptWebSocketAsync();
            //        var buffer = new byte[8192];

            //        async Task Relay(System.Net.WebSockets.WebSocket source, System.Net.WebSockets.WebSocket destination)
            //        {
            //            while (true)
            //            {
            //                var result = await source.ReceiveAsync(new ArraySegment<byte>(buffer), context.RequestAborted);
            //                if (result.MessageType == System.Net.WebSockets.WebSocketMessageType.Close)
            //                {
            //                    if (result.CloseStatus != null)
            //                    {
            //                        await destination.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, context.RequestAborted);
            //                    }
            //                    break;
            //                }
            //                await destination.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), result.MessageType, result.EndOfMessage, context.RequestAborted);
            //            }
            //        }

            //        var relayToServer = Relay(serverWebSocket, clientWebSocket);
            //        var relayToClient = Relay(clientWebSocket, serverWebSocket);
            //        await Task.WhenAny(relayToServer, relayToClient);
            //    }
            //    else
            //    {
            //        //context.Response.StatusCode = 400;
            //    }
            //});


            #endregion

            #region Configure Http Proxy

            #region Get Main Route

            app.MapGet("/", async (HttpContext httpContext, IHttpClientFactory httpClientFactory) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            #endregion

            #region Post Html Route

            app.MapPost("/AppApi/HtmlApi/GetViewComponentHtml", async (HttpContext httpContext, IHttpClientFactory httpClientFactory) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            app.MapPost("/AppApi/HtmlApi/GetPageComponentHtml", async (HttpContext httpContext, IHttpClientFactory httpClientFactory) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            #endregion

            #region Get Resource Route

            app.MapGet("/Resource/{*media_path}", async (HttpContext httpContext, IHttpClientFactory httpClientFactory, string media_path) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            app.MapGet("/Content/{*media_path}", async (HttpContext httpContext, IHttpClientFactory httpClientFactory, string media_path) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            #endregion

            #endregion

            #region Get/Post Pow Handlers

            #region Challenge

            //app.MapGet("/POWChallenge", (HttpContext context) =>
            //{
            //    string sessionKey = Guid.NewGuid().ToString("N");

            //    var claims = new List<Claim>();
            //    claims.Add(new Claim(ClaimTypes.UserData, sessionKey));
            //    string jwtchallenge = GetJWTToken(claims);
            //    (bool IsValid, ClaimsPrincipal? Principal) jwtTokenInfo = GetJWTTokenInfo(jwtchallenge);

            //    JsonObject retJson = new JsonObject();
            //    retJson.Add("powChallenge", jwtchallenge);
            //    retJson.Add("powDifficulty", PowDifficulty);
            //    string retJsonText = retJson.ToJsonString();

            //    return Results.Text(retJsonText, "application/json", Encoding.UTF8);
            //})
            //.WithName("GetPOWChallenge")
            //.WithDescription("POW Challenge Method")
            ////.ExcludeFromDescription()
            //.WithTags("Access");

            #endregion

            #region Verify

            //app.MapPost("/POWVerify", async (HttpContext context) =>
            //{
            //    JsonNode? paramJson = null;
            //    using (StreamReader stream = new StreamReader(context.Request.Body))
            //    {
            //        string? paramJsonText = await stream.ReadToEndAsync().ConfigureAwait(false);
            //        if (string.IsNullOrEmpty(paramJsonText) == false)
            //        {
            //            JsonNode jsonNode = JsonNode.Parse(paramJsonText)!;
            //            if (jsonNode != null)
            //            {
            //                paramJson = jsonNode;
            //            }
            //        }
            //    }

            //    string paramUrlHash = "";
            //    string paramPowChallenge = "";
            //    string paramPowNonce = "";
            //    if (paramJson != null)
            //    {
            //        JsonNode? paramUrlHashVal = paramJson["urlhash"];
            //        if (paramUrlHashVal != null)
            //        {
            //            paramUrlHash = paramUrlHashVal.ToString();
            //        }

            //        JsonNode? paramChallengeVal = paramJson["powChallenge"];
            //        if (paramChallengeVal != null)
            //        {
            //            paramPowChallenge = paramChallengeVal.ToString();
            //        }

            //        JsonNode? paramNonceVal = paramJson["nonce"];
            //        if (paramNonceVal != null)
            //        {
            //            paramPowNonce = paramNonceVal.ToString();
            //        }
            //    }

            //    if (string.IsNullOrEmpty(paramUrlHash) == false)
            //    {
            //        if (string.IsNullOrEmpty(paramPowChallenge) == false)
            //        {
            //            if (string.IsNullOrEmpty(paramPowNonce) == false)
            //            {
            //                (bool Success, string Message, string? PowChallenge, string? PowNonce, string UrlHash)
            //                powInfo = GetPowCookieInfo(context, paramUrlHash);

            //                var powChallenge = powInfo.PowChallenge;
            //                if (string.IsNullOrEmpty(powChallenge) == true)
            //                {
            //                    powChallenge = paramPowChallenge;
            //                }
            //                var powNonce = paramPowNonce;

            //                if ((string.IsNullOrEmpty(powChallenge) == false)
            //                    && (string.IsNullOrEmpty(powNonce) == false)
            //                    )
            //                {
            //                    string nonce = "";
            //                    if (string.IsNullOrEmpty(powNonce) == false)
            //                    {
            //                        int idxOfDash = powNonce.IndexOf("-");
            //                        if (idxOfDash > -1)
            //                        {
            //                            nonce = powNonce.Substring(idxOfDash + 1);
            //                        }
            //                    }

            //                    var hash = Sha256(powChallenge + nonce);
            //                    var target = new string('0', PowDifficulty);

            //                    if (hash.StartsWith(target))
            //                    {
            //                        string signedChallenge = "";
            //                        if (string.IsNullOrEmpty(powChallenge) == false)
            //                        {
            //                            int idxOfDash = powChallenge.IndexOf("-");
            //                            if (idxOfDash > -1)
            //                            {
            //                                signedChallenge = powChallenge.Substring(idxOfDash + 1);
            //                            }
            //                        }

            //                        if (DisablePowJWTValidation == false)
            //                        {
            //                            (bool IsValid, ClaimsPrincipal? Principal) jwtTokenInfo = GetJWTTokenInfo(signedChallenge);
            //                            if (jwtTokenInfo.IsValid == true)
            //                            {
            //                                #region Remote IP Verification

            //                                bool ipValid = false;
            //                                if (DisablePowJWTIPValidation == false)
            //                                {
            //                                    string ipKey = "127.0.0.1";
            //                                    string? remoteIpAddress = context.Connection.RemoteIpAddress?.ToString();
            //                                    if (string.IsNullOrEmpty(remoteIpAddress) == false)
            //                                    {
            //                                        ipKey = remoteIpAddress;
            //                                    }
            //                                    if (jwtTokenInfo.Principal != null)
            //                                    {
            //                                        foreach (var itemClaims in jwtTokenInfo.Principal.Claims)
            //                                        {
            //                                            if (itemClaims.Type == ClaimTypes.Dns)
            //                                            {
            //                                                if (itemClaims.Value == remoteIpAddress)
            //                                                {
            //                                                    ipValid = true;
            //                                                    break;
            //                                                }
            //                                            }
            //                                        }
            //                                    }
            //                                }
            //                                else
            //                                {
            //                                    ipValid = true;
            //                                }

            //                                #endregion

            //                                if (ipValid == true)
            //                                {
            //                                    SetPowInfo(context, powChallenge, paramUrlHash, powNonce);

            //                                    return Results.Ok("✅ PoW verified successfully.");
            //                                }
            //                                else
            //                                {
            //                                    return Results.BadRequest("POW IP Verification Failed");
            //                                }
            //                            }
            //                            else
            //                            {
            //                                return Results.BadRequest("POW Signature Verification Failed");
            //                            }
            //                        }
            //                        else
            //                        {
            //                            SetPowInfo(context, powChallenge, paramUrlHash, powNonce);

            //                            return Results.Text("✅ PoW verified successfully.");
            //                        }
            //                    }
            //                    else
            //                    {
            //                        return Results.BadRequest("POW Hash Verification Failed for the Difficult [" + PowDifficulty + "]");
            //                    }
            //                }
            //                else
            //                {
            //                    return Results.BadRequest("The Request Body does not contain the POW Nonce");
            //                }

            //            }
            //            else
            //            {
            //                return Results.BadRequest("Parameter Json does not have nonce key value");
            //            }
            //        }
            //        else
            //        {
            //            return Results.BadRequest("Parameter Json does not have powChallenge key value");
            //        }
            //    }
            //    else
            //    {
            //        return Results.BadRequest("Parameter Json does not have urlhash key value");
            //    }

            //})
            //.WithName("DoPOWVerify")
            //.WithDescription("POW Verify Method")
            ////.ExcludeFromDescription()
            //.WithTags("Access");

            #endregion

            #endregion

            #region CatchAll Route

            app.Map("{*catch_all}", async (HttpContext httpContext, IHttpClientFactory httpClientFactory) =>
            {
               string rawUrl = httpContext.Request.Path;
               var targetUri = new Uri(internalWebProxyUrl + rawUrl + httpContext.Request.QueryString);
               await ProxyRequest(httpContext, httpClientFactory, targetUri);
            });

            #endregion

        }
    }
}
