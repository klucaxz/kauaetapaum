using UnityEngine;

public class Inimigo : Personagem
{
    [SerializeField] private int dano = 1;

    public float raioDeVisao = 1;
    public CircleCollider2D visaoCollider2D;
   
    [SerializeField] private Transform posicaoPlayer;
    
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private bool andando = false;

    public void setDano(int dano)
    {
        this.dano = dano;
    }

    public int getDano()
    {
        return this.dano;
    }

    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (posicaoPlayer == null)
        {
            posicaoPlayer = GameObject.FindGameObjectWithTag("Player").transform;
        }

        raioDeVisao = visaoCollider2D.radius;

    }

  
    void Update()
    {
        
    }
}
