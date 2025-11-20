using UnityEngine;

/// <summary>
/// 지정된 위치(spawnPoint)에서 파티클 프리팹(particlePrefab)을 생성(Instantiate)합니다.
/// 총알 발사, 파이어볼 시전 등에 사용됩니다.
/// </summary>
public class ParticleSpawner : MonoBehaviour
{
    [Header("1. 생성할 파티클 프리팹")]
    [Tooltip("발사할 파티클 효과가 담긴 프리팹")]
    [SerializeField] private GameObject particlePrefab;

    [Header("2. 발사 위치 (옵션)")]
    [Tooltip("파티클이 생성될 기준 위치. (예: 총구, 지팡이 끝)\n없으면 이 오브젝트의 위치에서 생성됩니다.")]
    [SerializeField] private Transform spawnPoint;

    [Header("3. (선택) 발사 사운드")]
    [SerializeField] private AudioSource spawnSound;

    /// <summary>
    /// 이 함수를 외부(예: XR Interactable의 'On Activate' 이벤트)에서 호출하세요.
    /// </summary>
    /// 
    private void Start()
    {
        if(spawnPoint == null)
        {
            spawnPoint = this.transform;
        }
    }
    public void SpawnParticle()
    {
        // 1. 파티클 프리팹이 등록되어 있는지 확인
        if (particlePrefab == null)
        {
            Debug.LogWarning("Particle Prefab이 할당되지 않았습니다.", this);
            return;
        }

        // 2. 생성 위치 결정
        // spawnPoint가 지정되었으면 그 위치를, 아니면 이 스크립트가 붙은 오브젝트의 위치를 사용
        Vector3 position = (spawnPoint != null) ? spawnPoint.position : transform.position;
        Quaternion rotation = (spawnPoint != null) ? spawnPoint.rotation : transform.rotation;

        // 3. 파티클 생성 (핵심!)
        // Instantiate(무엇을, 어디에, 어떤 회전값으로);
        Instantiate(particlePrefab, position, rotation);

        // 4. (선택) 사운드 재생
        if (spawnSound != null)
        {
            spawnSound.Play();
        }
    }
}