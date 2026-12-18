using AutoMapper;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces;
using Oficina.Application.Validation;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces;

namespace Oficina.Application.Services;

public class ServicoService : IServicoService
{
    private readonly IServicoRepository _repository;
    private readonly IMapper _mapper;

    public ServicoService(IServicoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    #region Basic CRUD
    public async Task<IEnumerable<ServicoDto>> ObterTodosAsync()
    {
        var servicos = await _repository.ObterTodosAsync();

        return _mapper.Map<IEnumerable<ServicoDto>>(servicos);
    }

    public async Task<ServicoDto?> ObterPorIdAsync(int id)
    {
        var servico = await _repository.ObterPorIdAsync(id);

        return servico is null ? null : _mapper.Map<ServicoDto>(servico);
    }

    public async Task<ServicoDto> CriarAsync(ServicoInputDto dto)
    {
        ValidadorDeEntrada.Validar(dto);
        var servico = new Servico(dto.Descricao, dto.Valor, dto.Ativo);

        await _repository.AdicionarAsync(servico);

        return _mapper.Map<ServicoDto>(servico);
    }

    public async Task<bool> AtualizarAsync(int id, ServicoInputDto dto)
    {
        ValidadorDeEntrada.Validar(dto);
        var servico = await _repository.ObterPorIdAsync(id);

        if (servico is null)
            return false;

        servico.Atualizar(dto.Descricao, dto.Valor, dto.Ativo);

        await _repository.AtualizarAsync(servico);

        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var servico = await _repository.ObterPorIdAsync(id);

        if (servico is null)
            return false;

        await _repository.RemoverAsync(id);

        return true;
    }
    #endregion
}
