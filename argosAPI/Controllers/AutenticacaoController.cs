using argos.Infra.Data;
using argosAPI.Helpers;
using argosAPI.Models;
using argosAPI.Security;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace argosAPI.Controllers;

/// <summary>
/// Login e encerramento da sessão por cookie HttpOnly.
/// </summary>
[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController(ArgosDbContext db,CookieAuthenticationService authenticationService) : ControllerBase
{
    // Endpoint de login (POST /entrar) que valida o usuário e inicia a sessão autenticada.
    [HttpPost("entrar")]
    public async Task<IActionResult> Enter(
        LoginRequest request,
        CancellationToken ct) // Token para cancelar a requisição se o cliente desconectar ou o tempo estourar.
    {
        var user = await db.Usuarios.SingleOrDefaultAsync(
            x => x.Email == request.Email,
            ct);

        if (user is null
            || user.Status == 0
            || !string.Equals(
                user.SenhaHash,
                ApiRules.Sha256(request.Password),
                StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized(new ErrorResponse(
                "E-mail ou senha inválidos."));
        }

        await authenticationService.SignInAsync(
            user.Id,
            user.Nome,
            user.Email,
            user.Perfil);

        return Ok(new LoginResponse(user.Nome, user.Email));
    }
    // Endponit de sair (POST / sair) 
    [HttpPost("sair")]
    public async Task<IActionResult> Exit()
    {
        await authenticationService.SignOutAsync();

        return NoContent();
    }
}
