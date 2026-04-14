import { Text } from "@react-three/drei";

function NameText({ name }) {
  return (
    <Text
      position={[0, 3, 0]}
      fontSize={0.6}
      color="hotpink"
      anchorX="center"
      anchorY="middle"
    >
      Happy Birthday {name}!
    </Text>
  );
}

