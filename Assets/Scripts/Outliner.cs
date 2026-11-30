using UnityEngine;
using UnityEngine.EventSystems;

public class Outliner : MonoBehaviour
{
    private Transform highlight;
    private Transform selection;
    private RaycastHit raycastHit;

    

    void Update()
    {

        
        // Apagano el highlight del frame anterior
        if (highlight != null)
        {
            Outline ol = highlight.GetComponent<Outline>();
            if (ol != null) ol.enabled = false;
            highlight = null;
        }

        // Si no hay EventSystem o Cámara, salimos para no romper el juego
        if (EventSystem.current == null || Camera.main == null) return;

        // Highlight
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out raycastHit))
            {
                Transform hitTransform = raycastHit.transform;

                if (hitTransform.CompareTag("Selectable") && hitTransform != selection)
                {
                    Outline outline = hitTransform.GetComponent<Outline>();

                    // Si no tiene Outline, se lo añadimos
                    if (outline == null)
                    {
                        outline = hitTransform.gameObject.AddComponent<Outline>();
                        outline.OutlineColor = Color.magenta;
                        outline.OutlineWidth = 7.0f;
                    }

                    outline.enabled = true;
                    highlight = hitTransform;
                }
            }
        }

        // Selectionn
        if (Input.GetMouseButtonDown(0))
        {
            if (highlight != null)
            {
                // Apagar el outline de la seleccion anterior
                if (selection != null)
                {
                    Outline selOutline = selection.GetComponent<Outline>();
                    if (selOutline != null) selOutline.enabled = false;
                }

                // Seleccionamos el nuevo objeto
                selection = highlight;

                Outline currentOutline = selection.GetComponent<Outline>();
                if (currentOutline != null) currentOutline.enabled = true;

                highlight = null;
            }
            else
            {
                // Si hacemos clic en el vacío, deseleccionamosm, facil, sencillo y para toda la fmilia
                if (selection != null)
                {
                    Outline selOutline = selection.GetComponent<Outline>();
                    if (selOutline != null) selOutline.enabled = false;
                    selection = null;
                }
            }
        }

    }

}
