using UnityEngine;
using UnityEngine.UI;

public class Script : MonoBehaviour
{
    [SerializeField] Button dJump;
    [SerializeField] Button wJump;
    [SerializeField] Button idle;
    [SerializeField] Button hit;
    [SerializeField] Button run;

    [SerializeField] Animator ani;
    void Start()
    {
        dJump.onClick.AddListener(DoubleJump);
        wJump.onClick.AddListener(WallJump);
        hit.onClick.AddListener(Hit);
        idle.onClick.AddListener(Idle);
        run.onClick.AddListener(Run);
    }

    void DoubleJump()
    {
        ani.SetInteger("Switch", 1);
        ani.Play("DoubleJump");
        ani.SetInteger("Switch", 0);
    }

    void Hit()
    {
        ani.SetInteger("Switch", 2);
        ani.Play("Hit");
        ani.SetInteger("Switch", 0);
    }
    void Idle()
    {
        ani.SetInteger("Switch", 3);
        ani.Play("Idle");
        ani.SetInteger("Switch", 0);
    }
    void Run()
    {
        ani.SetInteger("Switch", 4);
        ani.Play("Run");
        ani.SetInteger("Switch", 0);
    }
    void WallJump()
    {
        ani.SetInteger("Switch", 5);
        ani.Play("WallJump");
        ani.SetInteger("Switch", 0);
    }
}
