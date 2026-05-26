using Newtonsoft.Json;
using System.Text;
using WebApiModels;
using WebApiModels.Interfaces;

namespace BIZ
{
    public class Procedimiento : IEjecutaProcedimiento
    {
        public string Error { get; private set; }
        private HttpClient client;
        public Procedimiento()
        {
            Error = "";
            client = new HttpClient();
            client.BaseAddress = new Uri(Params.ApiBaseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }
        public Respuesta EjecutarProcedimiento(Peticion peticion) => EjecutarProcedimientoAsync(peticion).Result;

        private async Task<Respuesta> EjecutarProcedimientoAsync(Peticion peticion)
        {
            try
            {
                string token = ObtenerToken().Result;
                if (token != null)
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    var c = JsonConvert.SerializeObject(peticion);
                    var body = new StringContent(c, Encoding.UTF8, "application/json");
                    HttpResponseMessage reponse = await client.PostAsync($"api/Procedimientos", body).ConfigureAwait(false);
                    var content = await reponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var respuesta = JsonConvert.DeserializeObject<Respuesta>(content);
                    if (reponse.IsSuccessStatusCode)
                    {
                        if (respuesta.Exito)
                        {
                            Error = "";
                            return respuesta;
                        }
                        else
                        {
                            Error = respuesta.Error;
                            return respuesta;
                        }
                    }
                    else
                    {
                        Error = respuesta.Error;
                        return respuesta;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
            
        }

        private async Task<string> ObtenerToken()
        {
            if (Params.token != null)
            {
                if (Params.token.Expira < DateTime.UtcNow)
                {
                    Params.token = null;
                    return ObtenerToken().Result;
                }
                else
                {
                    return Params.token.TokenString;
                }
            }
            else
            {
                try
                {
                    Login login = new Login()
                    {
                        NombreDeUsuario = Params.JWTUser,
                        Password = Params.JWTPassword
                    };
                    HttpContent content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync("api/Procedimientos/Auth", content).ConfigureAwait(false);
                    if (response.IsSuccessStatusCode)
                    {
                        var respuesta = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        var token = JsonConvert.DeserializeObject<Token>(respuesta);
                        Params.token = token;
                        return token.TokenString;
                    }
                    else
                    {
                        throw new Exception("Credenciales de uso de API invalidas...");
                    }
                }
                catch (Exception ex)
                {
                    Error = ex.Message;
                    return null;
                }
            }
        }
    }
}
