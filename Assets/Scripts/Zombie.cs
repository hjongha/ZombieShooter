using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Zombie : MonoBehaviour
{
    // ��ũ�� ��� �ִ��� �ƴ� �뵵 (��ũ�� ���󰡾��ϴ�)
    private Transform tank;
    // ���� ���ӿ�����Ʈ�� �ִ� AI Navigation(��ã��)�� ������ (������ ����, �̵� �뵵) 
    public NavMeshAgent agent;
    // �ִϸ����� �Ķ���͸� �����ϱ� ���� animator ����
    public Animator animator;
    // ������ ��� �ϸ� ����ϱ� ������ ��Ÿ�� ������
    private float cooltime;

    public Image hpBar;

    public float hp = 100;
    public float maxHP = 100;

    private void Start()
    {
        // ��ũ�� ������ ã���� ��ȿ�����̱� ������ ��ũ�� �� ���� ã��
        tank = GameObject.Find("Tank").transform;
        hp = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        // �Ÿ��� ���� �ൿ�� �ٸ��� ��
        float distance = Vector3.Distance(tank.position, transform.position);
        // ��û ����������� ����(��Ÿ�� ���� ����)
        if (distance < 1.5f && cooltime <= 0)
        {
            // �ִϸ����� ������ ������
            animator.SetBool("isAttack", true);
            animator.SetBool("isWalk", false);
            // �������� �ʰ� �������
            agent.isStopped = true;
            cooltime = 5f;
        }
        else
        {
            animator.SetBool("isAttack", false);
            animator.SetBool("isWalk", true);
            // ��ũ���� �ٰ��� �� �ֵ��� �������� ������(AI Navigation ����)
            agent.SetDestination(tank.position);
            // �����̵��� ��
            agent.isStopped = false;

            // ��Ÿ���� ������
            if (cooltime > 0) cooltime -= Time.deltaTime;
        }
    }

    void Animator_Attack()
    {
        // �����Ϸ��� ���� ������ �� �����Ƿ� �Ÿ��� �Ǵ���
        float distance = Vector3.Distance(tank.position, transform.position);
        if (distance < 1.5f)
        {
            tank.GetComponent<Tank>().TakeDamage(25);
        }
    }

    public void TakeDamage(int bulletPower)
    {
        hp -= bulletPower;
        hpBar.fillAmount = hp / maxHP;
        if (hp <= 0) Destroy(gameObject);
    }
}