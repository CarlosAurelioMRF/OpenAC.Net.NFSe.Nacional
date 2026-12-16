// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// ***********************************************************************
// <copyright file="NacionalEnderecos.cs" company="OpenAC .Net">
//		        		   The MIT License (MIT)
//	     		    Copyright (c) 2014-2026 Grupo OpenAC.Net
// </copyright>
// ***********************************************************************

using System;
using OpenAC.Net.NFSe.Nacional.Common.Types;

namespace OpenAC.Net.NFSe.Nacional.Webservice.Nacional;

/// <summary>
/// Endereços da Sefin Nacional e do ADN por versão do leiaute.
/// </summary>
/// <remarks>
/// A Sefin Nacional e o ADN mantêm, em paralelo, um endpoint por versão do leiaute: a 1.01 (NT 004 + NT 007) nos
/// endereços originais e a 1.02 (NT 009) sob <c>/v2</c>. Exemplos de produção:
/// <list type="bullet">
/// <item><c>https://sefin.nfse.gov.br/SefinNacional</c> → <c>https://sefin.nfse.gov.br/v2</c></item>
/// <item><c>https://adn.nfse.gov.br/contribuintes</c> → <c>https://adn.nfse.gov.br/v2/contribuintes</c></item>
/// </list>
/// Só são convertidos os hosts que começam por <c>sefin.</c> ou <c>adn.</c> (Sefin Nacional e ADN); os demais
/// (provedores municipais) ficam como estão.
/// </remarks>
public static class NacionalEnderecos
{
    private const string SegmentoV2 = "v2";

    /// <summary>
    /// Converte o endereço cadastrado (leiaute 1.01) para o endpoint da versão informada.
    /// </summary>
    /// <param name="url">Endereço cadastrado no arquivo de municípios.</param>
    /// <param name="versao">Versão do leiaute.</param>
    /// <returns>O endereço para a versão; sem alteração quando a versão não é a 1.02.</returns>
    public static string ParaVersao(string url, VersaoNFSe versao)
    {
        if (versao != VersaoNFSe.Ve102 || string.IsNullOrWhiteSpace(url)) return url;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return url;

        var host = uri.Host.ToLowerInvariant();

        var segmentos = uri.AbsolutePath.Trim('/')
            .Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        if (segmentos.Length > 0 && segmentos[0].Equals(SegmentoV2, StringComparison.OrdinalIgnoreCase)) return url;

        string caminho;
        if (host.StartsWith("sefin.", StringComparison.Ordinal))
        {
            // A base da 1.01 é /SefinNacional; na 1.02 o segmento é trocado por /v2.
            if (segmentos.Length > 0 && segmentos[0].Equals("SefinNacional", StringComparison.OrdinalIgnoreCase))
                segmentos[0] = SegmentoV2;
            else
                segmentos = Prefixar(segmentos);
            caminho = string.Join("/", segmentos);
        }
        else if (host.StartsWith("adn.", StringComparison.Ordinal))
        {
            caminho = string.Join("/", Prefixar(segmentos));
        }
        else
        {
            return url;
        }

        var builder = new UriBuilder(uri) { Path = "/" + caminho };
        var resultado = builder.Uri.GetLeftPart(UriPartial.Path);
        return uri.AbsolutePath.EndsWith("/", StringComparison.Ordinal) || caminho.Length == 0
            ? resultado
            : resultado.TrimEnd('/');
    }

    private static string[] Prefixar(string[] segmentos)
    {
        var novo = new string[segmentos.Length + 1];
        novo[0] = SegmentoV2;
        Array.Copy(segmentos, 0, novo, 1, segmentos.Length);
        return novo;
    }
}
