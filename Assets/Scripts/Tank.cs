using UnityEngine;

public class Tank : MonoBehaviour
{
    // 필드는 클래스에서 쓰일 데이터를 저장하는 곳	
    public GameObject Bullet;
    public Transform BulletPoint; 
    public float coolTime = 2f;

    public int HP = 100;

    // Update is called once per frame
    // Update는 매 프레임마다 실행되는 코드!
    void Update()
    {
        if (coolTime > 0f) coolTime -= Time.deltaTime;

        Move();
        Rotate();

        if (Input.GetKeyDown(KeyCode.Space)) Shoot();
    }

    // 앞뒤 키입력을 받아서 앞으로 보내주는 것! 1초에 속도는 3!
    void Move()
    {
        float vertical = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * vertical * Time.deltaTime * 3f);
    }

    // 좌우 키입력을 받아서 회전시키는 것! Vector3.up은 y축을 말하는 것이랍니다! 
    // Time.deltaTime * 90f기 때문에 1초에 90도가 돌아간다는 뜻입니다!
    void Rotate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * horizontal * Time.deltaTime * 90f);
    }
    void Shoot()
    {
        if (coolTime > 0) return;
        Instantiate(Bullet, BulletPoint.position, BulletPoint.rotation);
        coolTime += 2f;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
    }
}
