using UnityEngine;
using UnityEngine.UI;

namespace Plugin.AdminPanel
{
    // Вкладка "Альфа" в админ-панели.
    // Двери / красный свет / таймер / объявления берёт на себя ВСТРОЕННАЯ
    // альфа-боеголовка игры (через хуки onAPAWState / onAPAWDetonate,
    // см. официальную документацию: Hook ID -> Alpha Warhead).
    // Плагин лишь запускает её и дополнительно проигрывает свой трек всем игрокам.
    public class AlphaPanel : Akequ.Base.AdminPanel
    {
        private AudioClip _clipAlpha;

        public override string GetName()
        {
            return "Альфа";
        }

        public override void OnOpen()
        {
            Transform activateBtn = adminPanel.CreateButtonWithHeader("Альфа боеголовка", "Активировать").transform;
            activateBtn.localPosition = new Vector3(0, 0, 0);
            UIManager.BindAction(activateBtn.GetComponent<Button>().onClick, OnActivatePressed);

            Transform deactivateBtn = adminPanel.CreateButtonWithHeader("Альфа боеголовка", "Деактивировать").transform;
            deactivateBtn.localPosition = new Vector3(0, -100, 0);
            UIManager.BindAction(deactivateBtn.GetComponent<Button>().onClick, OnDeactivatePressed);
        }

        void OnActivatePressed()
        {
            SendToServer("ServerActivate");
        }

        void OnDeactivatePressed()
        {
            SendToServer("ServerDeactivate");
        }

        public void ServerActivate(Mirror.NetworkConnectionToClient conn)
        {
            Player admin = PlayerUtilities.GetServerPlayer(conn);
            if (admin == null || !admin.isAdmin)
                return;

            HookManager.Run("onAPAWState", true);

            SendToEveryone("ClientPlayAlphaSound");
        }

        public void ServerDeactivate(Mirror.NetworkConnectionToClient conn)
        {
            Player admin = PlayerUtilities.GetServerPlayer(conn);
            if (admin == null || !admin.isAdmin)
                return;

            HookManager.Run("onAPAWState", false);

            SendToEveryone("ClientStopAlphaSound");
        }

        public void ClientPlayAlphaSound()
        {
            ScriptHelper.LoadClip("alpha_sound.m4a", AudioType.UNKNOWN, clip =>
            {
                _clipAlpha = clip;

                AudioSource audioSource = Object.FindObjectOfType<AudioSource>();
                if (audioSource == null)
                    return;

                audioSource.volume = 1f;
                audioSource.clip = _clipAlpha;
                audioSource.loop = false;
                audioSource.Play();
            });
        }

        public void ClientStopAlphaSound()
        {
            AudioSource audioSource = Object.FindObjectOfType<AudioSource>();
            if (audioSource != null)
                audioSource.Stop();
        }
    }
}
