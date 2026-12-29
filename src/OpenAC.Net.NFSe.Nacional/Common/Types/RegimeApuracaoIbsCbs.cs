using OpenAC.Net.DFe.Core.Attributes;

namespace OpenAC.Net.NFSe.Nacional.Common.Types;

/// <summary>
/// Define o regime de apuração do IBS e da CBS do optante pelo Simples Nacional (regApIBSCBSSN).
/// </summary>
public enum RegimeApuracaoIbsCbs
{
    /// <summary>
    /// IBS e CBS apurados pelo Simples Nacional.
    /// </summary>
    [DFeEnum("1")]
    SimplesNacional,

    /// <summary>
    /// CBS apurada pelo Simples Nacional e IBS apurado pelo regime regular.
    /// </summary>
    [DFeEnum("2")]
    CbsSimplesNacionalIbsRegular,

    /// <summary>
    /// IBS e CBS apurados pelo regime regular.
    /// </summary>
    [DFeEnum("3")]
    Regular
}
