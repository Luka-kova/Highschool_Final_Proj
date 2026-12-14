using UnityEngine;
using System;

[CreateAssetMenu(
    fileName = "PlayerDeathEvent_SO",
    menuName = "Events/PlayerDeathEvent",
    order = 1)]
public class PlayerDeathEvent : ScriptableObject, IPlayerDeathRaiser
{
    private event Action listeners;

    public void Register(IPlayerDeathListener listener) => listeners += listener.OnPlayerDeath;
    public void Unregister(IPlayerDeathListener listener) => listeners -= listener.OnPlayerDeath;

    void IPlayerDeathRaiser.RaiseDeath() => listeners?.Invoke();
}
