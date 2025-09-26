using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Dongle lastDongle;
    public GameObject donglePrefab;
    public Transform dongleGroup;
    public GameObject effectPrefab;
    public Transform effectGroup;

    public int score;//점수
    public int maxLevel;
    public bool isover;

    private void Awake()
    {
        Application.targetFrameRate= 60;
    }
    void Start()
    {
        NextDongle();
    }

    Dongle GetDongle()
    {
        //이펙트 생성
        GameObject instantEffectObject = Instantiate(effectPrefab,effectGroup);
        ParticleSystem instantEffect = instantEffectObject.GetComponent<ParticleSystem>();

        //동글 생성
        GameObject instantDongleObject = Instantiate(donglePrefab,dongleGroup);
        Dongle instanDongle = instantDongleObject.GetComponent<Dongle>();
        instanDongle.effect = instantEffect;
        return instanDongle;
    }

    void NextDongle()
    {
        if (isover)
        {
            return;
        }
        
        Dongle newDongle = GetDongle();
        lastDongle = newDongle;
        lastDongle.manager = this;
        lastDongle.level = Random.Range(0, maxLevel);
        lastDongle.gameObject.SetActive(true);

        StartCoroutine("WaitNext");
    }
    
   IEnumerator WaitNext()
    {
        while (lastDongle != null)
        {

            yield return null;
        }
        
        yield return new WaitForSeconds(2.5f);

        NextDongle();
    }

    public void TouchDown()
    {
        if (lastDongle == null)
        {

            return;
        }
        
        
        lastDongle.Drag();
    }

    public void TouchUp()
    {
        if (lastDongle == null)
        {

            return;
        }

        lastDongle.Drop();
        lastDongle = null;
    }
    public void GameOver()
    {
        if (isover)
        {
            return;
        }
        isover = true;

        StartCoroutine("GameOverRoutine");
    }

    IEnumerator GameOverRoutine()
    {
        //1.장면 안에 활성화 되어있는 모든 동굴 가져오기

        Dongle[] dongles = FindObjectsOfType<Dongle>();

        //지우기 전에 모든 동글의 물리효과 비활성화
        for (int index = 0; index < dongles.Length; index++)
        {
            dongles[index].rigid.simulated = false;
        }

        //3.1번의 목록을 하나씩 접근해서 지우기
        for (int index = 0; index < dongles.Length; index++)
        {
            dongles[index].Hide(Vector3.up * 100);
            yield return new WaitForSeconds(0.1f);
        }
    }

}
