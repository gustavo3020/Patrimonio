using Patrimonio.Domain.Entities;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Domain.RendaVariavel.Entities;

public sealed class Operacao : EntidadeBase
{
    private Operacao(
        int estrategiaId,
        DateOnly data,
        TipoOpcao tipoOpcao,
        TipoNegociacao tipoNegociacao,
        string opcao,
        DateOnly vencimento,
        decimal strike,
        int quantidade,
        decimal preco,
        decimal liquidacao,
        decimal registro,
        decimal emolumentos,
        decimal corretagem,
        decimal iss,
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

    public int EstrategiaId { get; private set; }
    public DateOnly Data { get; private set; }
    public TipoOpcao TipoOpcao { get; private set; }
    public TipoNegociacao TipoNegociacao { get; private set; }
    public string Opcao { get; private set; }
    public DateOnly Vencimento { get; private set; }
    public decimal Strike { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Preco { get; private set; }
    public decimal Liquidacao { get; private set; }
    public decimal Registro { get; private set; }
    public decimal Emolumentos { get; private set; }
    public decimal Corretagem { get; private set; }
    public decimal Iss { get; private set; }
    public DateOnly? Encerramento { get; private set; }
    public bool? Exercido { get; private set; }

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
    /// <param name="encerramento">Data de encerramento.</param>
    /// <param name="exercido">Indica se a opção foi exercida.</param>
    /// <returns>Instância da entidade Operacao.</returns>
    public static Operacao Criar(
        int estrategiaId,
        DateOnly data,
        TipoOpcao tipoOpcao,
        TipoNegociacao tipoNegociacao,
        string opcao,
        DateOnly vencimento,
        decimal strike,
        int quantidade,
        decimal preco,
        decimal liquidacao,
        decimal registro,
        decimal emolumentos,
        decimal corretagem,
        decimal iss,
        DateOnly? encerramento,
        bool? exercido)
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
        decimal strike,
        int quantidade,
        decimal preco,
        decimal liquidacao,
        decimal registro,
        decimal emolumentos,
        decimal corretagem,
        decimal iss,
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
}
