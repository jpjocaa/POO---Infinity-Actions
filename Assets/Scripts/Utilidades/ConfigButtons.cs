
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UI;

public class ConfigButtons
{
    EventsOptions opcoesDeEventos = new();

    public void ConfigurarBotao(
        int indice,
        string texto,
        UnityAction acao,
        Button[] botoes)
    {
        Button botao = botoes[indice];

        botao.gameObject.SetActive(true);
        botao.GetComponentInChildren<TMP_Text>().text = texto;

        botao.onClick.RemoveAllListeners();
        botao.onClick.AddListener(acao);
    }

    public void CustomizarBotao(
        int indice,
        Sprite imagem,
        Button[] botoes)
    {
        Button botao = botoes[indice];
        botao.image.sprite = imagem;
    }

    public void ConfigurarBotaoDeSucesso(
        int indice,
        string texto,
        int limite,
        int bonus,
        string msgSucesso,
        string msgFalha,
        string Bool,
        string Animation,
        Button[] botoes,
        GameManager manager,
        AnimationManager Animanager)
    {
        ConfigurarBotao(
            indice,
            texto,
            () => opcoesDeEventos.ResolverAcao(
                manager,
                limite,
                bonus,
                msgSucesso,
                msgFalha,
                Bool,
                Animation,
                Animanager
            ),
            botoes
        );
    }
}
