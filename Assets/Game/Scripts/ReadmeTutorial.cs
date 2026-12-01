using System;
using System.Collections;
using UnityEngine;

public class ReadmeTutorial : MonoBehaviour
{
    
    void OnEnable()
    {
        G.events.FileArrived += FileArrivedReaction;
        G.events.FileDecided += FileDecidedReaction;
        G.events.InfectionChanged += InfectionChangedReaction;
        G.events.DiscomfortChanged += DiscomfortChangedReaction;
    }
    
    void OnDisable()
    {
        G.events.FileArrived -= FileArrivedReaction; //если вам нужно будет чтобы readme престал реагировать на один из типов представленных тут отпишитесь от него, как в этом методе, или удалите/выключите объект чтобы readme полностью замолчал
        G.events.FileDecided -= FileDecidedReaction;
        G.events.InfectionChanged -= InfectionChangedReaction;
        G.events.DiscomfortChanged -= DiscomfortChangedReaction;
    }
    
    private void Start()
    {
        StartCoroutine(ReadmeTextCoroutine());
    }
    
    private IEnumerator ReadmeTextCoroutine() //приветсвенная фраза в начале смены
    {
        G.bgmusic.ChangeToGameMusic();
        G.events.RaiseConsoleMessage("<#175DBF>[README] Привет, ты новый тут? Кажется наш пользователь установил новую версию Антивируса. И это ты!</color> \n"); //Сообщения readme писать вот так
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Давай я помогу тебе здесь освоиться.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Твоя задача — проверять файлы на наличие вирусов.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Для этого у тебя есть <#19a020>Вирусопедия</color> и дополнительные проверки.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f);
        G.events.RaiseConsoleMessage("<#175DBF>[README] Чтобы их открыть, используй кнопки ниже.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] В Вирусопедии ты найдёшь всю нужную тебе информацию.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Там же и объяснено, как пользоваться дополнительными проверками.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f);
        G.events.RaiseConsoleMessage("<#175DBF>[README] На каждом файле у тебя всего одна попытка его сканирования!</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Чтобы отправить файл в карантин, нажми</color> <#D82533>красный рычаг.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] Чтобы пропустить файл, нажми</color> <#19a020>зелёный рычаг.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f); 
        G.events.RaiseConsoleMessage("<#175DBF>[README] В крайнем левом окне находится досье текущего файла. В окне по середине — непосредственно сам файл.</color> \n");
        G.audio.PlaySFX("readme-message");
        yield return new WaitForSeconds(5f);
        G.events.RaiseConsoleMessage("<#175DBF>[README] Надеюсь, тебе это поможет. Будь бдителен! Пока.</color> \n");
        G.audio.PlaySFX("readme-message");
    }
    
    void FileArrivedReaction(FileData f) //тут readme реагирует на то что пришёл файл (если мы это нормально не настроим и не сделаем в первой смене задержку то фразы наедут друг на друга, но там вроде в шифт конфиге или в шифт менеджере есть ползунок с задержкой)
    {
        // G.events.RaiseConsoleMessage("Смотри, пришёл файл."); //Сообщения писать точно также
        //yield return new WaitForSeconds(2f); это не корутина тут такие паузы не сработают я хз как это делать если честно
    }
    
    void FileDecidedReaction(FileData f, Decision decision) //реакция на нажатие рычага и принятие решения
    {                                                       //если хотите можете добавить разные реакции на исход, тут в методе передаются данные о файле и enum решения, через два if else можно написать
        // G.events.RaiseConsoleMessage("Отлично, ты принял решение");
    }
    
    void InfectionChangedReaction(int amount) // < вот эти вводные которые я не использую нужны чтобы делегат принял метод в себя и отправил ему сообщение активации
    {
        // G.events.RaiseConsoleMessage("Кажется, ты пропустил вирус");
    }
    
    void DiscomfortChangedReaction(int amount) // < во вот эти да да
    {
        // G.events.RaiseConsoleMessage("Похоже, ты удалил безопасный файл");
    }
    
    //я надеюсь я всё понятно объяснил
}
