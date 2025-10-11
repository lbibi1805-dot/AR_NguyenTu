using DG.Tweening;
using UnityEngine;

public class QuestionSelectOptions : Question
{
    public ItemRW[] items;

    public override void Next()
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (!items[i].IsRight())
            {
                nextButton.transform.localScale = Vector3.one;
                nextButton.transform.DOShakeScale(1);
                return;
            }
        }
        Hide();
        nextQuestion.Show();
    }
}
