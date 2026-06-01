using UnityEngine;
using UnityEngine.UI;

public class Grids : MonoBehaviour
{
    [SerializeField] private GameObject _cellPrefab;
    [SerializeField] private Transform _leftGrid;
    [SerializeField] private Transform _rightGrid;
    [SerializeField] private Game _gameManager;

    [SerializeField] private int _rows = 10;
    [SerializeField] private int _columns = 10;

    void Start()
    {
        _gameManager.Init(_rows, _columns);

        CreateGrid(_leftGrid, Color.cyan, true);
        CreateGrid(_rightGrid, Color.red, false);

        _gameManager.ShowPlayerShips();
    }

    void CreateGrid(Transform parent, Color color, bool isPlayerGrid)
    {
        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < _columns; j++)
            {
                GameObject cell = Instantiate(_cellPrefab, parent);
                cell.GetComponent<Image>().color = color;

                var btnScript = cell.GetComponent<CellButton>();
                btnScript.gameManager = _gameManager;
                btnScript.row = i;
                btnScript.column = j;
                btnScript.isPlayerGrid = isPlayerGrid;

                if (isPlayerGrid)
                    _gameManager.playerButtons[i, j] = cell.GetComponent<Button>();
                else
                    _gameManager.enemyButtons[i, j] = cell.GetComponent<Button>();
            }
        }
    }

}
