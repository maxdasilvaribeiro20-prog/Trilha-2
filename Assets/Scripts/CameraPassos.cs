using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraPassos : MonoBehaviour
{
    [Header("Referências")]
    public CinemachineBasicMultiChannelPerlin noiseCinemachine;
    public CharacterController controller;

    [Header("Configuração Parado")]
    public float amplitudeParado = 0.2f;
    public float frequenciaParado = 0.5f;

    [Header("Configuração Andando")]
    public float amplitudeAndando = 1.2f;
    public float frequenciaAndando = 1.8f;

    [Header("Configuração Correndo (Shift)")]
    public float amplitudeCorrendo = 2.2f;
    public float frequenciaCorrendo = 3.0f;

    [Header("Suavização")]
    public float velocidadeTransicao = 6f;

    void Update()
    {
        if (noiseCinemachine == null || controller == null) return;

        Vector3 velocidadeHorizontal = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float velocidadeAtual = velocidadeHorizontal.magnitude;

        float alvoAmplitude = amplitudeParado;
        float alvoFrequencia = frequenciaParado;

        if (velocidadeAtual > 0.2f && controller.isGrounded)
        {
            bool correndo = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

            if (correndo)
            {
                alvoAmplitude = amplitudeCorrendo;
                alvoFrequencia = frequenciaCorrendo;
            }
            else
            {
                alvoAmplitude = amplitudeAndando;
                alvoFrequencia = frequenciaAndando;
            }
        }

        noiseCinemachine.AmplitudeGain = Mathf.Lerp(noiseCinemachine.AmplitudeGain, alvoAmplitude, Time.deltaTime * velocidadeTransicao);
        noiseCinemachine.FrequencyGain = Mathf.Lerp(noiseCinemachine.FrequencyGain, alvoFrequencia, Time.deltaTime * velocidadeTransicao);
    }
}