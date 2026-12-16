// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// ***********************************************************************
// <copyright file="EmitenteRepresentanteNFSe.cs" company="OpenAC .Net">
//		        		   The MIT License (MIT)
//	     		    Copyright (c) 2014-2026 Grupo OpenAC.Net
// </copyright>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Representante do emitente (grupo <c>emitRepres</c>, TCEmitRepres - leiaute 1.02, NT 009 item 2.18).
/// </summary>
/// <remarks>
/// Gerado pela Sefin Nacional na NFS-e e nos eventos quando a nota é emitida por terceiro que representa o
/// emitente (representante legal, estabelecimento com a mesma raiz de CNPJ ou procuração eletrônica).
/// </remarks>
public sealed partial class EmitenteRepresentanteNFSe
{
    /// <summary>
    /// Indicador do tipo de representação (<c>indRepresentacao</c>: 1, 2 ou 3).
    /// </summary>
    [DFeElement(TipoCampo.Int, "indRepresentacao", Min = 1, Max = 1, Ocorrencia = Ocorrencia.Obrigatoria)]
    public int IndicadorRepresentacao { get; set; }

    /// <summary>
    /// CNPJ do representante. Aceita CNPJ alfanumérico; a formatação informada é descartada.
    /// </summary>
    [DFeElement(TipoCampo.Str, "CNPJ", Min = 14, Max = 14, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? CNPJ
    {
        get;
        set => field = value.SomenteAlfanumerico();
    }

    /// <summary>
    /// CPF do representante.
    /// </summary>
    [DFeElement(TipoCampo.StrNumber, "CPF", Min = 11, Max = 11, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? CPF { get; set; }
}
