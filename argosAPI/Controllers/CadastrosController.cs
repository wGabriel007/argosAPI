using System.Security.Claims;
using argos.Domain.Enums;
using argos.Application.Validation;
using argos.Domain.Entities;
using argos.Infra.Data;
using argosAPI.Helpers;
using argosAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace argosAPI.Controllers;

/// <summary>
/// Endpoints de autarquias, critérios, associações e etapas.
/// </summary>
[ApiController]
[Route("api")]
[Authorize]
public sealed class CadastrosController(ArgosDbContext db) : ControllerBase
{
    [HttpPost("autarquias")]
    public async Task<IActionResult> CreateAgency(
        AutarquiaRequest request,
        CancellationToken ct)
    {
        if (CadastroRegrasNegocio.ValidarCnpj(request.Cnpj) is not null)
        {
            return BadRequest(new ErrorResponse("CNPJ inválido."));
        }

        if (CadastroRegrasNegocio.ValidarTelefone(request.Phone)
            is string telefoneError)
        {
            return BadRequest(new ErrorResponse(telefoneError));
        }

        if (EnumRegras.ValidarStatusAutarquia(
                request.Status,
                out var status) is string statusError)
        {
            return BadRequest(new ErrorResponse(statusError));
        }

        var cnpj = CadastroRegrasNegocio.NormalizarCnpj(request.Cnpj);

        if (await db.Autarquias.AnyAsync(x => x.Cnpj == cnpj, ct))
        {
            return Conflict(new ErrorResponse("CNPJ já cadastrado."));
        }

        // O ID é gerado pelo identity do banco; o valor enviado no POST é ignorado.
        var entity = new Autarquia
        {
            Cnpj         = cnpj,
            NomeFantasia = request.Name,
            RazaoSocial  = request.LegalName,
            Email        = request.Email,
            Telefone     = request.Phone,
            Status       = status
        };

        db.Autarquias.Add(entity);
        await db.SaveChangesAsync(ct);

        return Created($"/api/autarquias/{entity.Id}", Agency(entity));
    }

    [HttpPut("autarquias/{id:int}")]
    public async Task<IActionResult> UpdateAgency(int id,AutarquiaRequest request,CancellationToken ct)
    {
        if (CadastroRegrasNegocio.ValidarCnpj(request.Cnpj) is not null)
        {
            return BadRequest(new ErrorResponse("CNPJ inválido."));
        }

        if (CadastroRegrasNegocio.ValidarTelefone(request.Phone)
            is string telefoneError)
        {
            return BadRequest(new ErrorResponse(telefoneError));
        }

        if (EnumRegras.ValidarStatusAutarquia(
                request.Status,
                out var status) is string statusError)
        {
            return BadRequest(new ErrorResponse(statusError));
        }

        var entity = await db.Autarquias.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Autarquia não encontrada."));
        }

        var cnpj = CadastroRegrasNegocio.NormalizarCnpj(request.Cnpj);

        if (await db.Autarquias.AnyAsync(
                x => x.Id != id && x.Cnpj == cnpj,
                ct))
        {
            return Conflict(new ErrorResponse("CNPJ já cadastrado."));
        }

        entity.Cnpj            = cnpj;
        entity.NomeFantasia    = request.Name;
        entity.RazaoSocial     = request.LegalName;
        entity.Email           = request.Email;
        entity.Telefone        = request.Phone;
        entity.Status          = status;
        entity.DataAtualizacao = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return Ok(Agency(entity));
    }

    [HttpPost("criterios")]
    public async Task<IActionResult> CreateCriterion(CriterioRequest request,CancellationToken ct)
    {
        var typeError = EnumRegras.ValidarTipoCriterio(
            request.Type,
            out var type);

        if (typeError is not null)
        {
            return BadRequest(new ErrorResponse(typeError));
        }

        var statusError = EnumRegras.ValidarStatusCriterio(
            request.Status,
            out var status);

        if (statusError is not null)
        {
            return BadRequest(new ErrorResponse(statusError));
        }

        // O ID é gerado pelo identity do banco; o valor enviado no POST é ignorado.
        var entity = new Criterio
        {
            Nome        = request.Name,
            Tipo        = type,
            Responsavel = request.Responsible,
            Status      = status
        };

        db.Criterios.Add(entity);
        await db.SaveChangesAsync(ct);

        return Created($"/api/criterios/{entity.Id}", Criterion(entity));
    }

    [HttpPut("criterios/{id:int}")]
    public async Task<IActionResult> UpdateCriterion(int id,CriterioRequest request,CancellationToken ct)
    {
        if (id != request.Id)
        {
            return BadRequest(new ErrorResponse(
                "O id da URL deve ser igual ao id do corpo."));
        }

        var typeError = EnumRegras.ValidarTipoCriterio(
            request.Type,
            out var type);

        if (typeError is not null)
        {
            return BadRequest(new ErrorResponse(typeError));
        }

        var statusError = EnumRegras.ValidarStatusCriterio(
            request.Status,
            out var status);

        if (statusError is not null)
        {
            return BadRequest(new ErrorResponse(statusError));
        }

        var entity = await db.Criterios.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Critério não encontrado."));
        }

        entity.Nome            = request.Name;
        entity.Tipo            = type;
        entity.Responsavel     = request.Responsible;
        entity.Status          = status;
        entity.DataAtualizacao = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return Ok(Criterion(entity));
    }

    [HttpDelete("criterios/{id:int}")]
    public async Task<IActionResult> DeleteCriterion(
        int id,
        CancellationToken ct)
    {
        var entity = await db.Criterios.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Critério não encontrado."));
        }

        db.Criterios.Remove(entity);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpPost("associacoes")]
    public async Task<IActionResult> CreateAssociation(AssociacaoRequest request,CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Responsible))
        {
            return BadRequest(new ErrorResponse(
                "O responsável é obrigatório."));
        }

        var agency = await db.Autarquias.FindAsync([request.AgencyId], ct);
        var criterion = await db.Criterios.FindAsync([request.CriterionId], ct);

        if (agency is null || criterion is null)
        {
            return NotFound(new ErrorResponse(
                "Autarquia ou critério não encontrado."));
        }

        if (agency.Status != EnumStatusAutarquia.Ativa
            || criterion.Status != EnumStatusCriterio.Ativa)
        {
            return Conflict(new ErrorResponse(
                "Autarquia e critério precisam estar ativos."));
        }

        if (await db.AutarquiaCriterios.AnyAsync(
                x => x.AutarquiaId  == request.AgencyId
                    && x.CriterioId == request.CriterionId,
                ct))
        {
            return Conflict(new ErrorResponse(
                "Este critério já está associado à autarquia."));
        }

        // O ID é gerado pelo identity do banco; o valor enviado no POST é ignorado.
        var entity = new AutarquiaCriterio
        {
            AutarquiaId = request.AgencyId,
            CriterioId  = request.CriterionId,
            Responsavel = request.Responsible
        };

        db.AutarquiaCriterios.Add(entity);
        await db.SaveChangesAsync(ct);

        return Created($"/api/associacoes/{entity.Id}", Association(entity));
    }

    [HttpDelete("associacoes/{id:int}")]
    public async Task<IActionResult> DeleteAssociation(int id,CancellationToken ct)
    {
        var entity = await db.AutarquiaCriterios.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Associação não encontrada."));
        }

        db.AutarquiaCriterios.Remove(entity);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpPost("etapas")]
    public async Task<IActionResult> CreateStage(EtapaRequest request,CancellationToken ct)
    {
        var result = await ValidateStage(request, ct);

        if (result.Error is not null)
        {
            return result.Error;
        }

        var association = await db.AutarquiaCriterios
            .AsNoTracking()
            .SingleAsync(x => x.Id == request.AssociationId, ct);

        var userId = CurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new ErrorResponse(
                "Usuário autenticado inválido."));
        }

        if (await db.Controles.AnyAsync(
                x => x.AutarquiaId == association.AutarquiaId,
                ct))
        {
            return Conflict(new ErrorResponse(
                "A autarquia já possui uma etapa."));
        }

        var entity = ToStage(
            request,
            association.AutarquiaId,
            userId.Value,
            result.Start,
            result.Due,
            result.Completed);

        db.Controles.Add(entity);
        await db.SaveChangesAsync(ct);

        return Created(
            $"/api/etapas/{entity.Id}",
            Stage(entity, request.AssociationId));
    }

    [HttpPut("etapas/{id:int}")]
    public async Task<IActionResult> UpdateStage(int id,EtapaRequest request,CancellationToken ct)
    {
        var result = await ValidateStage(request, ct);

        if (result.Error is not null)
        {
            return result.Error;
        }

        var entity = await db.Controles.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Etapa não encontrada."));
        }

        var association = await db.AutarquiaCriterios
            .AsNoTracking()
            .SingleAsync(x => x.Id == request.AssociationId, ct);

        var userId = CurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new ErrorResponse(
                "Usuário autenticado inválido."));
        }

        if (await db.Controles.AnyAsync(
                x => x.Id != id
                    && x.AutarquiaId == association.AutarquiaId,
                ct))
        {
            return Conflict(new ErrorResponse(
                "A autarquia já possui uma etapa."));
        }

        entity.AutarquiaId     = association.AutarquiaId;
        entity.UsuarioId       = userId.Value;
        entity.Sei             = ApiRules.NormalizeProcess(request.Process);
        entity.DataInicio      = result.Start;
        entity.DataPrevista    = result.Due;
        entity.DataFinal       = result.Completed;
        entity.DataAtualizacao = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        return Ok(Stage(entity, request.AssociationId));
    }

    [HttpDelete("etapas/{id:int}")]
    public async Task<IActionResult> DeleteStage(int id,CancellationToken ct)
    {
        var entity = await db.Controles.FindAsync([id], ct);

        if (entity is null)
        {
            return NotFound(new ErrorResponse("Etapa não encontrada."));
        }

        db.Controles.Remove(entity);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    private async Task<(
        IActionResult? Error,
        DateOnly Start,
        DateOnly Due,
        DateOnly? Completed)> ValidateStage(
        EtapaRequest request,
        CancellationToken ct)
    {
        var process = CadastroRegrasNegocio.NormalizarProcesso(request.Process);

        if (CadastroRegrasNegocio.ValidarProcesso(process) is not null)
        {
            return (
                BadRequest(new ErrorResponse(
                    "Processo SEI inválido. Use o formato 0000000000.000000/0000-00.")),
                default,
                default,
                null);
        }

        if (!CadastroRegrasNegocio.TentarConverterData(request.Start, out var start))
        {
            return (
                BadRequest(new ErrorResponse(
                    "Data de início inválida. Use dd/MM/yyyy ou yyyy-MM-dd.")),
                default,
                default,
                null);
        }

        if (!CadastroRegrasNegocio.TentarConverterData(request.Due, out var due))
        {
            return (
                BadRequest(new ErrorResponse(
                    "Data prevista inválida. Use dd/MM/yyyy ou yyyy-MM-dd.")),
                default,
                default,
                null);
        }

        if (due < start)
        {
            return (
                BadRequest(new ErrorResponse(
                    "A data final prevista não pode ser anterior ao início.")),
                default,
                default,
                null);
        }

        if (!string.IsNullOrWhiteSpace(request.Completed)
            && (!CadastroRegrasNegocio.TentarConverterData(request.Completed, out var completed)
                || completed < start
                || completed > CadastroRegrasNegocio.HojeBrasilia()))
        {
            return (
                BadRequest(new ErrorResponse("Data de conclusão inválida.")),
                default,
                default,
                null);
        }

        if (!await db.AutarquiaCriterios.AnyAsync(
                x => x.Id == request.AssociationId,
                ct))
        {
            return (
                NotFound(new ErrorResponse("Associação não encontrada.")),
                default,
                default,
                null);
        }

        DateOnly? final = null;

        if (!string.IsNullOrWhiteSpace(request.Completed)
            && CadastroRegrasNegocio.TentarConverterData(request.Completed, out var completedDate))
        {
            final = completedDate;
        }

        return (null, start, due, final);
    }

    private int? CurrentUserId()
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id)
            ? id
            : null;
    }

    private static Controle ToStage(
        EtapaRequest request,
        int autarquiaId,
        int usuarioId,
        DateOnly start,
        DateOnly due,
        DateOnly? completed)
    {
        return new Controle
        {
            AutarquiaId  = autarquiaId,
            UsuarioId    = usuarioId,
            Sei          = CadastroRegrasNegocio.NormalizarProcesso(request.Process),
            DataInicio   = start,
            DataPrevista = due,
            DataFinal    = completed
        };
    }

    private static object Agency(Autarquia entity)
    {
        return new
        {
            id        = entity.Id,
            name      = entity.NomeFantasia,
            legalName = entity.RazaoSocial,
            cnpj      = entity.Cnpj,
            email     = entity.Email,
            phone     = entity.Telefone,
            status    = entity.Status.ToString()
        };
    }

    private static object Criterion(Criterio entity)
    {
        return new
        {
            id          = entity.Id,
            name        = entity.Nome,
            type        = entity.Tipo.ToString(),
            responsible = entity.Responsavel,
            status      = entity.Status.ToString()
        };
    }

    private static object Association(AutarquiaCriterio entity)
    {
        return new
        {
            id          = entity.Id,
            agencyId    = entity.AutarquiaId,
            criterionId = entity.CriterioId,
            responsible = entity.Responsavel
        };
    }

    private static object Stage(Controle entity, int associationId)
    {
        return new
        {
            id        = entity.Id,
                        associationId,
            process   = entity.Sei,
            start     = entity.DataInicio.ToString("yyyy-MM-dd"),
            due       = entity.DataPrevista.ToString("yyyy-MM-dd"),
            completed = entity.DataFinal?.ToString("yyyy-MM-dd") ?? string.Empty
        };
    }
}
