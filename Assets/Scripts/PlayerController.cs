using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private CharacterController _characterController;
    private Vector2 _input;
    private Vector3 _movement;

    [SerializeField] private float _speed;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue inputValue)
    {
        _input = inputValue.Get<Vector2>();
    }

    private void Update()
    {
        _movement = new Vector3(_input.x, 0, _input.y);
        _movement = _movement * _speed * Time.deltaTime;

        _characterController.Move(_movement);
    }   
}
