using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_TESTE.Controllers
{
    [Route("/")] //rota padrão

    [ApiController]
    public class PrincipalController : ControllerBase
    {
        public PrincipalController() { }

        [HttpGet()] //endpoint
        public ActionResult Inicial ()
        {
            return Ok(new { status = "up" }); // criando um objeto sem dizer a estrutura dele/ estrutura propria

        }

        [HttpGet("info")] 
        public ActionResult Info()
        {
            return Ok(new { status = "Renata" }); // criando um objeto sem dizer a estrutura dele/ estrutura propria

        }

        [HttpPost("login")]

        public ActionResult Login([FromBody]Usuario _usuario)
        {
            if (_usuario.Email != "renata@gmail.com" || _usuario.Password != "123")
            {
                return BadRequest(new { mensagem = "Usuario e/ ou senha incorretos" });
            }


            return Ok(new { mensagem = "Login realizado com sucesso" });

        }

    }
}
