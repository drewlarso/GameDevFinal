using UnityEngine;

public class Selectable : MonoBehaviour
{
    public GameObject myCollider;
    public Combatant myCombatant;
    public Outline myOutline;
    public GameObject aura;

    private void Start()
    {
        Deselect();
    }

    public void Select()
    {
        aura.SetActive(true);
        // myOutline.OutlineWidth = 10;
    }

    public void Deselect()
    {
        aura.SetActive(false);
        // myOutline.OutlineWidth = 0;
    }
}
