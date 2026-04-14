import { useFrame } from "@react-three/fiber";
import { useRef } from "react";

function Candles({ position }) {
  const flame = useRef();

  useFrame((state) => {
    flame.current.scale.y =
      1 + Math.sin(state.clock.elapsedTime * 10) * 0.2;
  });

  return (
    <group position={position}>
      {/* Candle body */}
      <mesh position={[0, 0.4, 0]}>
        <cylinderGeometry args={[0.1, 0.1, 0.8, 16]} />
        <meshStandardMaterial color="white" />
      </mesh>

      {/* Flame */}
      <mesh ref={flame} position={[0, 0.9, 0]}>
        <sphereGeometry args={[0.12, 16, 16]} />
        <meshStandardMaterial
          color="orange"
          emissive="yellow"
        />
      </mesh>
    </group>
  );
}

export default Candles