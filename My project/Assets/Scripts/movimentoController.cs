using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class movimentoController : NetworkBehaviour
{
    private CharacterController characterController;
    public float velocidade = 5f;
    public Animator animator;

    [Networked] public int Score { get; set; }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_AddScore(int points)
    {
        Score += points;
    }


    public void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 direcao = new Vector3(horizontal, 0, vertical);
            if (direcao.magnitude > 0.1f)
            {





                characterController.Move(
                    transform.forward * vertical * velocidade * Runner.DeltaTime);

                float velocidadeRotacao = velocidade * 50f;
                transform.Rotate(new Vector3(0,
                    horizontal * velocidadeRotacao * Runner.DeltaTime,
                    0));



                animator.SetBool("podeAndar", true);
            }
            else
            {
                animator.SetBool("podeAndar", false);
            }


        }
    }
}