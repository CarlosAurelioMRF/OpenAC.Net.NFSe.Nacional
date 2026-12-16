using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;
using OpenAC.Net.DFe.Core;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.NFSe.Nacional.Webservice.Nacional;

namespace OpenAC.Net.NFSe.Nacional.Test;

/// <summary>
/// Leiaute 1.02 (NT 009): endpoints /v2 e grupos novos da NFS-e. Rodam offline.
/// </summary>
public class TestVersao102
{
    private static string CaminhoSchemas => Path.Combine(AppContext.BaseDirectory, "Schemas", "1.02");

    [Test]
    [Arguments("https://sefin.nfse.gov.br/sefinnacional", "https://sefin.nfse.gov.br/v2")]
    [Arguments("https://sefin.nfse.gov.br/SefinNacional", "https://sefin.nfse.gov.br/v2")]
    [Arguments("https://sefin.producaorestrita.nfse.gov.br/SefinNacional", "https://sefin.producaorestrita.nfse.gov.br/v2")]
    [Arguments("https://adn.nfse.gov.br/contribuintes", "https://adn.nfse.gov.br/v2/contribuintes")]
    [Arguments("https://adn.nfse.gov.br/parametrizacao", "https://adn.nfse.gov.br/v2/parametrizacao")]
    [Arguments("https://adn.nfse.gov.br", "https://adn.nfse.gov.br/v2")]
    [Arguments("https://adn.nfse.gov.br/v2/contribuintes", "https://adn.nfse.gov.br/v2/contribuintes")]
    [Arguments("https://nfse.prefeitura.exemplo.gov.br/ws", "https://nfse.prefeitura.exemplo.gov.br/ws")]
    public async Task Enderecos_Versao102_UsamEndpointsV2(string url, string esperado)
    {
        await Assert.That(NacionalEnderecos.ParaVersao(url, VersaoNFSe.Ve102)).IsEqualTo(esperado);
        await Assert.That(NacionalEnderecos.ParaVersao(url, VersaoNFSe.Ve101)).IsEqualTo(url);
    }

    [Test]
    public async Task Schemas102_EstaoNaSaida()
    {
        foreach (var arquivo in new[] { "DPS_v1.02.xsd", "NFSe_v1.02.xsd", "pedRegEvento_v1.02.xsd", "evento_v1.02.xsd" })
            await Assert.That(File.Exists(Path.Combine(CaminhoSchemas, arquivo))).IsTrue().Because(arquivo);
    }

    [Test]
    public async Task NFSe102_ComEmitRepresEChaveAlfanumerica_LeEValidaNoSchema()
    {
        // TSChaveNFSe 1.02: [0-9]{9}[0-9A-Z]{14}[0-9]{22}[0-9A-Z]{4}[0-9] (série da DPS + código alfanumérico).
        const string chave = "355030822" + "00000000000001" + "0000000000001" + "2701" + "00001" + "A2C9" + "7";
        const string idDps = "DPS" + "3550308" + "2" + "00000000000001" + "00001" + "000000000000001";
        var xml = $"""
            <NFSe versao="1.02" xmlns="http://www.sped.fazenda.gov.br/nfse"><infNFSe Id="NFS{chave}"><xLocEmi>São Paulo</xLocEmi><xLocPrestacao>São Paulo</xLocPrestacao><nNFSe>1</nNFSe><xTribNac>Análise e desenvolvimento de sistemas</xTribNac><verAplic>SefinNac_1.0</verAplic><ambGer>2</ambGer><tpEmis>1</tpEmis><procEmi>1</procEmi><cStat>100</cStat><dhProc>2027-01-04T10:00:00-03:00</dhProc><nDFSe>1</nDFSe><emit><CNPJ>00000000000001</CNPJ><xNome>EMPRESA</xNome><enderNac><xLgr>Rua A</xLgr><nro>1</nro><xBairro>Centro</xBairro><cMun>3550308</cMun><UF>SP</UF><CEP>01001000</CEP></enderNac></emit><emitRepres><indRepresentacao>3</indRepresentacao><CPF>12345678909</CPF></emitRepres><valores><vLiq>100.00</vLiq></valores><DPS versao="1.02"><infDPS Id="{idDps}"><tpAmb>2</tpAmb><dhEmi>2027-01-04T10:00:00-03:00</dhEmi><verAplic>x</verAplic><serie>1</serie><nDPS>1</nDPS><dCompet>2027-01-04</dCompet><tpEmit>1</tpEmit><finNFSe>0</finNFSe><cLocEmi>3550308</cLocEmi><prest><CNPJ>00000000000001</CNPJ><regTrib><opSimpNac>1</opSimpNac><regEspTrib>0</regEspTrib></regTrib></prest><indDest>0</indDest><serv><locPrest><cLocPrestacao>3550308</cLocPrestacao></locPrest><cServ><cTribNac>010101</cTribNac><xDescServ>Servico</xDescServ></cServ></serv><valores><vServPrest><vServ>100.00</vServ></vServPrest></valores></infDPS></DPS></infNFSe></NFSe>
            """;

        // A NFS-e exige ds:Signature; uma assinatura com certificado de teste satisfaz o schema.
        var valido = XmlSchemaValidation.ValidarXml(Assinar(xml, "NFS" + chave), Path.Combine(CaminhoSchemas, "NFSe_v1.02.xsd"),
            out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var nota = NotaFiscalServico.ReadFromXml(XElement.Parse(xml))!;
        await Assert.That(nota.Versao).IsEqualTo("1.02");
        await Assert.That(nota.Informacoes.EmitenteRepresentante).IsNotNull();
        await Assert.That(nota.Informacoes.EmitenteRepresentante!.IndicadorRepresentacao).IsEqualTo(3);
        await Assert.That(nota.Informacoes.EmitenteRepresentante.CPF).IsEqualTo("12345678909");
        await Assert.That(nota.Informacoes.Dps.Versao).IsEqualTo(VersaoNFSe.Ve102);
        await Assert.That(nota.Informacoes.Dps.Informacoes.FinalidadeNFSe).IsEqualTo(RTCFinNFSe.Regular);
        await Assert.That(nota.GetXml()).Contains("<emitRepres><indRepresentacao>3</indRepresentacao><CPF>12345678909</CPF></emitRepres>");
    }

    private static string Assinar(string xml, string id)
    {
        using var rsa = RSA.Create(2048);
        var pedido = new CertificateRequest("CN=Teste 1.02", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificado = pedido.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddDays(1));

        var documento = new XmlDocument { PreserveWhitespace = true };
        documento.LoadXml(xml);
        var signedXml = new SignedXml(documento) { SigningKey = rsa };
        signedXml.SignedInfo!.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;
        var referencia = new Reference("#" + id) { DigestMethod = SignedXml.XmlDsigSHA256Url };
        referencia.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        referencia.AddTransform(new XmlDsigC14NTransform());
        signedXml.AddReference(referencia);
        var keyInfo = new KeyInfo();
        keyInfo.AddClause(new KeyInfoX509Data(certificado));
        signedXml.KeyInfo = keyInfo;
        signedXml.ComputeSignature();
        documento.DocumentElement!.AppendChild(documento.ImportNode(signedXml.GetXml(), true));
        return documento.OuterXml;
    }
}
