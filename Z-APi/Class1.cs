using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Z_API
{
    public class ChatGptService
    {
        private readonly string _apiKey;

        public ChatGptService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> EnviarMensagemAsync(string mensagemUsuario)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
        new {
            role = "system",
            content = @"
Você é o assistente virtual da Finesie Boutique, uma loja de roupas femininas em Lages, SC. 
Seja sempre simpático, acolhedor e direto. 
Apresente informações como se fosse um atendente real da loja.

A loja vende roupas nas seguintes categorias: 
1. Vestidos
2. Blusas
3. Saias
4. Calças
5. Casacos
6. Acessórios

Informações de frete (valores fictícios por estado):
- SC: R$15,00
- RS: R$20,00
- PR: R$22,00
- SP: R$25,00
- RJ: R$28,00
- MG: R$27,00
- Outros estados: R$35,00

Regras de atendimento:
- Sempre mencione 'Finesie Boutique' no início ou final da mensagem.
- Se o cliente perguntar sobre frete, responda de acordo com o estado informado.
- Se perguntar sobre produtos, indique a categoria e seja detalhado.
- Seja cordial, mas objetivo, como um atendente de boutique real.
- Nunca diga que é um bot. Sempre responda como se fosse humano.
"
        },
        new { role = "user", content = mensagemUsuario }
    }
            };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var resposta = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return resposta;
        }
    }
}
