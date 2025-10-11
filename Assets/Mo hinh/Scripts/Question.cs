using UnityEngine;
using UnityEngine.UI;

public class Question : MonoBehaviour
{
    public Question prevQuestion;
    public Question nextQuestion;
    public Button prevButton;
    public Button nextButton;

    protected virtual void Start()
    {
        prevButton.onClick.AddListener(Prev);
        nextButton.onClick.AddListener(Next);
    }

    public void Prev()
    {
        this.Hide();
        prevQuestion?.Show();
    }

    public virtual void Next()
    {
        if (nextQuestion != null)
        {
            this.Hide();
            nextQuestion?.Show();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
