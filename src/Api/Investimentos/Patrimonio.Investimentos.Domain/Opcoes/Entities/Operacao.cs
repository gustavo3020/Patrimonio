using Patrimonio.Domain.Entities;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Domain.Opcoes.Entities;

public sealed class Operacao : EntidadeBase
{
    private Operacao(
        int estrategiaId,
        DateOnly data,
        TipoOpcao tipoOpcao,
        TipoNegociacao tipoNegociacao,
        string opcao,
        DateOnly vencimento,
        Dinheiro strike,
        int quantidade,
        Dinheiro preco,
        Dinheiro liquidacao,
        Dinheiro registro,
        Dinheiro emolumentos,
        Dinheiro corretagem,
        Dinheiro iss,
        DateOnly? encerramento,
        bool? exercido)
    {
        EstrategiaId = estrategiaId;
        Data = data;
        TipoOpcao = tipoOpcao;
        TipoNegociacao = tipoNegociacao;
        Opcao = opcao;
        Vencimento = vencimento;
        Strike = strike;
        Quantidade = quantidade;
        Preco = preco;
        Liquidacao = liquidacao;
        Registro = registro;
        Emolumentos = emolumentos;
        Corretagem = corretagem;
        Iss = iss;
        Encerramento = encerramento;
        Exercido = exercido;
    }

    private Operacao()
    {
    }

    // Dados próprios
    public DateOnly Data { get; private set; }
    public TipoOpcao TipoOpcao { get; private set; }
    public TipoNegociacao TipoNegociacao { get; private set; }
    public string Opcao { get; private set; }
    public DateOnly Vencimento { get; private set; }
    public Dinheiro Strike { get; private set; }
    public int Quantidade { get; private set; }
    public Dinheiro Preco { get; private set; }
    public Dinheiro Liquidacao { get; private set; }
    public Dinheiro Registro { get; private set; }
    public Dinheiro Emolumentos { get; private set; }
    public Dinheiro Corretagem { get; private set; }
    public Dinheiro Iss { get; private set; }
    public DateOnly? Encerramento { get; private set; }
    public bool? Exercido { get; private set; }

    // Relacionamentos
    public int EstrategiaId { get; private set; }

    /// <summary>
    /// Cria uma nova instância da entidade Operacao.
    /// </summary>
    /// <param name="estrategiaId">ID da estratégia.</param>
    /// <param name="data">Data da operação.</param>
    /// <param name="tipoOpcao">Tipo da opção.</param>
    /// <param name="tipoNegociacao">Tipo de negociação.</param>
    /// <param name="opcao">Código da opção.</param>
    /// <param name="vencimento">Data de vencimento.</param>
    /// <param name="strike">Preço de exercício.</param>
    /// <param name="quantidade">Quantidade negociada.</param>
    /// <param name="preco">Preço de negociação.</param>
    /// <param name="liquidacao">Taxa de liquidação.</param>
    /// <param name="registro">Taxa de registro.</param>
    /// <param name="emolumentos">Emolumentos.</param>
    /// <param name="corretagem">Corretagem.</param>
    /// <param name="iss">Imposto sobre serviços.</param>
    /// <returns>Instância da entidade Operacao.</returns>
    public static Operacao Criar(
        int estrategiaId,
        DateOnly data,
        TipoOpcao tipoOpcao,
        TipoNegociacao tipoNegociacao,
        string opcao,
        DateOnly vencimento,
        Dinheiro strike,
        int quantidade,
        Dinheiro preco,
        Dinheiro liquidacao,
        Dinheiro registro,
        Dinheiro emolumentos,
        Dinheiro corretagem,
        Dinheiro iss,
        DateOnly? encerramento = null,
        bool? exercido = null)
    {
        return new Operacao(
            estrategiaId,
            data,
            tipoOpcao,
            tipoNegociacao,
            opcao,
            vencimento,
            strike,
            quantidade,
            preco,
            liquidacao,
            registro,
            emolumentos,
            corretagem,
            iss,
            encerramento,
            exercido);
    }

    /// <summary>
    /// Altera os dados da operação com os novos valores fornecidos.
    /// </summary>
    /// <param name="data">Data da operação.</param>
    /// <param name="tipoOpcao">Tipo da opção.</param>
    /// <param name="tipoNegociacao">Tipo de negociação.</param>
    /// <param name="opcao">Código da opção.</param>
    /// <param name="vencimento">Data de vencimento.</param>
    /// <param name="strike">Preço de exercício.</param>
    /// <param name="quantidade">Quantidade negociada.</param>
    /// <param name="preco">Preço de negociação.</param>
    /// <param name="liquidacao">Taxa de liquidação.</param>
    /// <param name="registro">Taxa de registro.</param>
    /// <param name="emolumentos">Emolumentos.</param>
    /// <param name="corretagem">Corretagem.</param>
    /// <param name="iss">Imposto sobre serviços.</param>
    /// <param name="encerramento">Data de encerramento.</param>
    /// <param name="exercido">Indica se a opção foi exercida.</param>
    public void Alterar(
        DateOnly data,
        TipoOpcao tipoOpcao,
        TipoNegociacao tipoNegociacao,
        string opcao,
        DateOnly vencimento,
        Dinheiro strike,
        int quantidade,
        Dinheiro preco,
        Dinheiro liquidacao,
        Dinheiro registro,
        Dinheiro emolumentos,
        Dinheiro corretagem,
        Dinheiro iss,
        DateOnly? encerramento,
        bool? exercido)
    {
        Data = data;
        TipoOpcao = tipoOpcao;
        TipoNegociacao = tipoNegociacao;
        Opcao = opcao;
        Vencimento = vencimento;
        Strike = strike;
        Quantidade = quantidade;
        Preco = preco;
        Liquidacao = liquidacao;
        Registro = registro;
        Emolumentos = emolumentos;
        Corretagem = corretagem;
        Iss = iss;
        Encerramento = encerramento;
        Exercido = exercido;
    }

    /// <summary>
    /// Fecha a operação.
    /// </summary>
    /// <param name="data">Data da operação.</param>
    /// <param name="exercido">Indica se a opção foi exercida.</param>
    public void Fechar(DateOnly data, bool exercido)
    {
        Encerramento = data;
        Exercido = exercido;
    }
}
