function Cake() {
    return (
      <>
        {/* Bottom layer */}
        <mesh position={[0, 0.5, 0]}>
          <cylinderGeometry args={[3, 3, 1, 32]} />
          <meshStandardMaterial color="#f2c1a0" />
        </mesh>
  
        {/* Top layer */}
        <mesh position={[0, 1.3, 0]}>
          <cylinderGeometry args={[2, 2, 0.6, 32]} />
          <meshStandardMaterial color="#f7a6c8" />
        </mesh>
      </>
    );
  }

  export default Cake