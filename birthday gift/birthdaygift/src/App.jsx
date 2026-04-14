
import { Canvas } from "@react-three/fiber";
import { OrbitControls } from "@react-three/drei";
import Cake from "../componets/Cake";
import Candles from "../componets/Candles";
export default function App() {
  return (
    <Canvas camera={{ position: [0, 5, 10], fov: 50 }}>
      <ambientLight intensity={0.5} />
      <directionalLight position={[5, 10, 5]} intensity={1} />

      <OrbitControls />
      <Cake/>
      <Candles/>
    </Canvas>
  );
}
