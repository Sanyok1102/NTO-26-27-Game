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
        G.events.RaiseConsoleMessage("Привет, ты новый тут?"); //Сообщения readme писать вот так
        yield return new WaitForSeconds(2f); //пауза между сообщениями в секундах
        G.events.RaiseConsoleMessage("<#0000FF>Я - README. Я расскажу что тебе нужно делать</color>");
    }
    
    void FileArrivedReaction(FileData f) //тут readme реагирует на то что пришёл файл (если мы это нормально не настроим и не сделаем в первой смене задержку то фразы наедут друг на друга, но там вроде в шифт конфиге или в шифт менеджере есть ползунок с задержкой)
    {
        G.events.RaiseConsoleMessage("Смотри, пришёл файл."); //Сообщения писать точно также
        //yield return new WaitForSeconds(2f); это не корутина тут такие паузы не сработают я хз как это делать если честно
    }
    
    void FileDecidedReaction(FileData f, Decision decision) //реакция на нажатие рычага и принятие решения
    {                                                       //если хотите можете добавить разные реакции на исход, тут в методе передаются данные о файле и enum решения, через два if else можно написать
        G.events.RaiseConsoleMessage("Отлично, ты принял решение");
    }
    
    void InfectionChangedReaction(int amount) // < вот эти вводные которые я не использую нужны чтобы делегат принял метод в себя и отправил ему сообщение активации
    {
        G.events.RaiseConsoleMessage("Кажется, ты пропустил вирус");
    }
    
    void DiscomfortChangedReaction(int amount) // < во вот эти да да
    {
        G.events.RaiseConsoleMessage("Похоже, ты удалил безопасный файл");
    }
    
    //я надеюсь я всё понятно объяснил
}
