class_name Player extends CharacterBody2D

var move_speed = 100.0

func _physics_process(delta):
	var dir : Vector2 = Vector2.ZERO
	if Input.is_action_pressed("down"):
		dir.y += 1
		print("S / going Down")
		$AnimatedSprite2D.play("walk_down")
	if Input.is_action_pressed("up"):
		dir.y -= 1
		print("W / going Up")
		$AnimatedSprite2D.play("walk_up")
	if Input.is_action_pressed("left"):
		dir.x -= 1
		print("A / going Left")
		$AnimatedSprite2D.play("walk_left")
	if Input.is_action_pressed("right"):	
		dir.x += 1
		print("D / goin right")		
		$AnimatedSprite2D.play("walk_right")
	if dir.length() > 0:
		dir = dir.normalized()
		
	velocity = dir * move_speed	
	move_and_slide()
	pass
