using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class FazerJogo : MonoBehaviour
{
    public TMP_Text TextoPergunta;
    public TMP_Text TextoResposta1;
    public TMP_Text TextoResposta2;
    public TMP_Text Pontos;
    public Button botao1;
    public Button botao2;
    public RawImage fundo;    
    public Texture imagem1;
      public Texture imagem2;
        public Texture imagem3;
          public Texture imagem4;
            public Texture imagem5;


    

    private int pontos;
    private int onde = 0;
    private int qual;
    int[] result = new int[5];
string[] perguntas = new string[]
{
    "Does coal pollute the air?",
    "Is wind energy clean?",
    "Does solar make smoke?",
    "What does oil release?",
    "Is nuclear low in emissions?",
    "Does gas pollute less than coal?",
    "Do dams make clean energy?",
    "Can waves make electricity?",
    "Why use clean energy?",
    "What makes most air pollution?"
};

string[] respostasCertas = new string[]
{
    "Yes, a lot",
    "Yes, no smoke",
    "No, it's clean",
    "Harmful gases",
    "Yes, but has risks",
    "Yes, but still pollutes",
    "Yes, water power",
    "Yes, from sea motion",
    "Less fumes, better air",
    "Coal and oil"
};

string[] respostasErradas = new string[]
{
    "Coal cleans the air",
    "Wind makes smoke",
    "Solar burns fuel",
    "Oil makes clean air",
    "Nuclear makes thick smog",
    "Gas is 100% clean",
    "Dams make smoke",
    "Waves can't make energy",
    "Clean energy adds smog",
    "Waves and sun"
};


    public void nova()
    {
        EventSystem.current.SetSelectedGameObject(null);
if (pontos<-20)
{
    fundo.texture=imagem1;
}
else if(pontos<0)
{
    fundo.texture=imagem2;
}
else if(pontos<20)
{fundo.texture=imagem3;}
else if(pontos<30)
{fundo.texture=imagem4;}
else{fundo.texture=imagem5;}
        if (onde < 5)
        {
            TextoPergunta.text = perguntas[result[onde]];
            qual = Random.Range(0, 2); // Corrigido para incluir 0 e 1

            // Remove listeners antigos
            botao1.onClick.RemoveAllListeners();
            botao2.onClick.RemoveAllListeners();

            if (qual == 1)
            {
                
                TextoResposta1.text = respostasErradas[result[onde]];
                TextoResposta2.text = respostasCertas[result[onde]];
                botao1.onClick.AddListener(errou);
                botao2.onClick.AddListener(acertou);
            }
            else
            {

                TextoResposta2.text = respostasErradas[result[onde]];
                TextoResposta1.text = respostasCertas[result[onde]];
                botao2.onClick.AddListener(errou);
                botao1.onClick.AddListener(acertou);
            }

            onde++;
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
    }

    void Start()
    {
        int i = 0;
        while (i < 5)
        {
            int num = Random.Range(0, 10); 
            if (!result.Contains(num))
            {
                result[i] = num;
                i++;
            }
        }
        nova();
    }

    public void acertou()
    {
        pontos += 10;
        Pontos.text = "Points - " + pontos.ToString();
        nova();
    }

    public void errou()
    {
        pontos -= 10;
        Pontos.text = "Points - " + pontos.ToString();
        nova();
    }
}
