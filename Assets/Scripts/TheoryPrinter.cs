using UnityEngine;

public class TheoryPrinter : MonoBehaviour
{
    [TextArea(8, 30)]
    public string theoryText =
        "=== Завдання 1 ===\n" +
        "Animator - це компонент Unity, що відтворює анімації GameObject через стейт-машину.\n" +
        "1) Animator посилається на Animator Controller.\n" +
        "2) Controller містить States, Transitions,\n" +
        "   Parameters та Layers.\n" +
        "3) Кожен State тримає AnimationClip — послідовність ключових кадрів (keyframes),\n" +
        "   що описують зміну властивостей (Transform, Material, тощо) у часі.\n" +
        "4) Переходи активуються параметрами або умовами; Animator щокадрово обчислює\n" +
        "   позу за анімаційними кривими (AnimationCurve) активного стану і застосовує її\n" +
        "   до пов'язаних властивостей об'єкта.\n" +
        "5) Анімацію можна створити без жодного скрипта: достатньо AnimationClip + Controller\n" +
        "   з цим кліпом як Default State, призначеного в Animator на об'єкті.";

    void Start()
    {
        Debug.Log(theoryText);
    }
}
