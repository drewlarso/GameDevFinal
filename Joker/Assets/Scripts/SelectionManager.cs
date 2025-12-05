using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public List<Selectable> selectables;
    public List<Selectable> selected = new();
    public bool canSelect = false;
    public int targetCount;

    public List<Combatant> GetAllCombatants =>
        selectables.Select(s => s.GetComponent<Combatant>()).ToList();

    private void Start()
    {
        foreach (Selectable selectable in selectables)
        {
            Combatant combatant = selectable.GetComponent<Combatant>();
            combatant.OnDied.AddListener((c) => selectables.Remove(selectable));
        }
    }

    private void Update()
    {
        if (!canSelect)
        {
            foreach (Selectable selectable in selected)
                selectable.Deselect();

            selected.Clear();
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Selectable hitSelectable = hit.transform.parent.GetComponent<Selectable>();

            if (hitSelectable != null && selectables.Contains(hitSelectable))
            {
                if (Input.GetMouseButtonUp(0))
                {
                    if (selected.Contains(hitSelectable))
                    {
                        hitSelectable.Deselect();
                        selected.Remove(hitSelectable);
                    }
                    else
                    {
                        if (selected.Count < targetCount)
                        {
                            hitSelectable.Select();
                            selected.Add(hitSelectable);
                        }
                    }
                }
            }
        }
    }

    public List<Combatant> GetCombatants()
    {
        List<Combatant> myList = new();
        foreach (Selectable selectable in selected)
        {
            Combatant combatant = selectable.GetComponent<Combatant>();
            if (combatant != null)
                myList.Add(combatant);
        }
        return myList;
    }
}
