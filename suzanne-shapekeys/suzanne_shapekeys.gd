extends Node3D

@onready var animation_player: AnimationPlayer = $AnimationPlayer

@onready var mesh_instance: MeshInstance3D = $Suzanne

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	animation_player.play("Suzanne_001Action")


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass
	
func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed:
		# Tecla 0: Reseta tudo para 0.0 (Volta para a Mesh Base)
		if event.keycode == KEY_0:
			transicao_suave("blend_shapes/Key 1", 0.0)
			transicao_suave("blend_shapes/Key 2", 0.0)
			transicao_suave("blend_shapes/Key 3", 0.0)
			transicao_suave("blend_shapes/SimpleDeform", 0.0)
			print("Resetado para a base")
			
		# Tecla 1: Ativa a Key 1 
		elif event.keycode == KEY_1:
			transicao_suave("blend_shapes/Key 1", 1.0)
			print("Key 1 ativada")
			
		# Tecla 2: Ativa a Key 2
		elif event.keycode == KEY_2:
			transicao_suave("blend_shapes/Key 2", 1.0)
			print("Key 2 ativada")
		
		# Tecla 3: Ativa a Key 3
		elif event.keycode == KEY_3:
			transicao_suave("blend_shapes/Key 3", 1.0)
			print("Key 3 ativada")
		
		# Tecla 4: Ativa a Simple Deform
		elif event.keycode == KEY_4:
			transicao_suave("blend_shapes/SimpleDeform", 1.0)
			print("Simple Deform ativada")
	
	
func transicao_suave(propriedade: String, valor_destino: float, duracao: float = 0.3) -> void:
	if mesh_instance:
		var tween = create_tween()
		
		# Animamos a propriedade e aplicamos a interpolação e o easing
		tween.tween_property(mesh_instance, propriedade, valor_destino, 0.5)
		tween.set_trans(Tween.TRANS_CUBIC)
		tween.set_ease(Tween.EASE_IN_OUT)
