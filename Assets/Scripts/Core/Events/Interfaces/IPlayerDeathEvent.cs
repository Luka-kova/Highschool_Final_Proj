using UnityEngine;

public interface IPlayerDeathListener
{
    void OnPlayerDeath();
}

public interface IPlayerDeathRaiser
{
    void RaiseDeath();
}